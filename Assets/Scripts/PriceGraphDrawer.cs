using System.Collections.Generic;
using UnityEngine;

public class PriceGraphDrawer : MonoBehaviour
{
    [Header("데이터 소스")]
    [SerializeField] private PriceManager priceManager;
    [SerializeField] public string currencyKey = "SC"; // "SC" 또는 "UJH"
    [SerializeField] private float sampleInterval = 3f;  // PriceManager 갱신 주기와 맞추는 것을 권장
    [SerializeField] private int maxPoints = 10;         // 최대 10개 점

    [Header("1. 시간축(X축) 좌표 설정")]
    [SerializeField] private float startX = -5f;
    [SerializeField] private float endX = 5f;
    [SerializeField] private float baseAxisY = -2f; // 시작점과 끝점의 공통 Y좌표

    [Header("2. 가격 비율 축(Y축) 범위")]
    [SerializeField] private float minY = -2f;
    [SerializeField] private float maxY = 3f;

    [Header("4. 선 스타일")]
    [SerializeField] private Material lineMaterial; // Unlit/Color 또는 Sprites/Default 권장
    [SerializeField] private float lineWidth = 0.08f;
    [SerializeField] private Color risingColor = Color.red;
    [SerializeField] private Color fallingColor = Color.blue;
    [SerializeField] private Color flatColor = Color.gray;
    [SerializeField] private bool showAxisLine = true;

    private readonly List<float> priceHistory = new List<float>();
    private readonly List<LineRenderer> segmentRenderers = new List<LineRenderer>();
    private LineRenderer axisRenderer;
    private float timer;

    private void Awake()
    {
        EnsureLineMaterial();
        CreateAxisRenderer();
        EnsureSegmentPool(Mathf.Max(1, maxPoints - 1));
    }

    public void Graph()
    {
        float latestPrice = priceManager.GetPrice(currencyKey);
        RecordPrice(latestPrice);
        RedrawGraph();
    }

    public void RecordPrice(float price)
    {
        if (price <= 0f) return;

        priceHistory.Add(price);
        if (priceHistory.Count > maxPoints)
        {
            priceHistory.RemoveAt(0);
        }
    }

    public void ClearGraph()
    {
        priceHistory.Clear();
        HideAllSegments();
    }

    private void RedrawGraph()
    {
        DrawAxisLine();

        int count = priceHistory.Count;
        if (count == 0)
        {
            HideAllSegments();
            return;
        }

        // 구간 내 최소/최대 가격 계산
        float minPrice = float.MaxValue;
        float maxPrice = float.MinValue;
        for (int i = 0; i < count; i++)
        {
            if (priceHistory[i] < minPrice) minPrice = priceHistory[i];
            if (priceHistory[i] > maxPrice) maxPrice = priceHistory[i];
        }

        float priceRange = maxPrice - minPrice;
        Vector3[] points = new Vector3[count];

        for (int i = 0; i < count; i++)
        {
            // 점이 1개일 때는 시작점 X에, 2개 이상이면 [startX, endX]에 균등 배치
            float xT = (maxPoints <= 1) ? 0f : (float)i / (maxPoints - 1);
            float x = Mathf.Lerp(startX, endX, xT);

            // 가격 비율(0~1) -> [minY, maxY] 매핑
            float ratioY = Mathf.Approximately(priceRange, 0f)
                ? 0.5f
                : (priceHistory[i] - minPrice) / priceRange;

            float y = Mathf.Lerp(minY, maxY, Mathf.Clamp01(ratioY));
            points[i] = new Vector3(x, y, 0f);
        }

        int neededSegments = Mathf.Max(0, count - 1);
        EnsureSegmentPool(neededSegments);

        for (int i = 0; i < segmentRenderers.Count; i++)
        {
            LineRenderer lr = segmentRenderers[i];
            if (i < neededSegments)
            {
                float prevPrice = priceHistory[i];
                float currPrice = priceHistory[i + 1];

                Color segColor = flatColor;
                if (currPrice > prevPrice) segColor = risingColor;
                else if (currPrice < prevPrice) segColor = fallingColor;

                lr.gameObject.SetActive(true);
                lr.startColor = segColor;
                lr.endColor = segColor;
                lr.startWidth = lineWidth;
                lr.endWidth = lineWidth;
                lr.SetPosition(0, points[i]);
                lr.SetPosition(1, points[i + 1]);
            }
            else
            {
                lr.gameObject.SetActive(false);
            }
        }
    }

    private void DrawAxisLine()
    {
        if (axisRenderer == null) return;

        axisRenderer.gameObject.SetActive(showAxisLine);
        if (!showAxisLine) return;

        axisRenderer.startWidth = lineWidth * 0.5f;
        axisRenderer.endWidth = lineWidth * 0.5f;
        axisRenderer.SetPosition(0, new Vector3(startX, baseAxisY, 0.1f));
        axisRenderer.SetPosition(1, new Vector3(endX, baseAxisY, 0.1f));
    }

    private void CreateAxisRenderer()
    {
        GameObject axisObj = new GameObject("TimeAxisLine");
        axisObj.transform.SetParent(transform, false);

        axisRenderer = axisObj.AddComponent<LineRenderer>();
        ConfigureLineRenderer(axisRenderer, Color.white * 0.5f);
    }

    private void EnsureSegmentPool(int count)
    {
        while (segmentRenderers.Count < count)
        {
            GameObject segObj = new GameObject($"Segment_{segmentRenderers.Count}");
            segObj.transform.SetParent(transform, false);

            LineRenderer lr = segObj.AddComponent<LineRenderer>();
            ConfigureLineRenderer(lr, flatColor);
            segmentRenderers.Add(lr);
        }
    }

    private void ConfigureLineRenderer(LineRenderer lr, Color color)
    {
        lr.useWorldSpace = true;
        lr.positionCount = 2;
        lr.material = lineMaterial;
        lr.startColor = color;
        lr.endColor = color;
        lr.numCapVertices = 4;
        lr.numCornerVertices = 4;
    }

    private void HideAllSegments()
    {
        for (int i = 0; i < segmentRenderers.Count; i++)
        {
            segmentRenderers[i].gameObject.SetActive(false);
        }
    }

    private void EnsureLineMaterial()
    {
        if (lineMaterial != null) return;

        Shader shader = Shader.Find("Sprites/Default");
        if (shader != null)
        {
            lineMaterial = new Material(shader);
        }
    }
}
