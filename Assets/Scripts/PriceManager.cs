using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json.Linq;

public class PriceManager : MonoBehaviour
{
    private static readonly string Url = "http://localhost:8080/getprices";
    float interval = 3f;

    Dictionary<string, float> CurrencyDict = new Dictionary<string, float>
    {
        { "Source Code", 0f },
        { "STEW", 0f },
        { "Entoropy", 0f },
        { "Matholic", 0f },
    };

    public PriceGraphDrawer priceGraphDrawer;
    void Start()
    {
        StartCoroutine(GetRequest());
        StartCoroutine(RepeatRequest());
    }

    IEnumerator RepeatRequest()
    {
        while (true)
        {
            yield return new WaitForSeconds(interval);
            yield return StartCoroutine(GetRequest());
            priceGraphDrawer.Graph();
            Debug.Log("타이머 반복 실행!");
        }
    }

    public float GetPrice(string currency)
    {
        Debug.Log($"상품 정보 요청: {currency}");
        if (CurrencyDict.TryGetValue(currency, out float rate))
        {
            return rate;
        }
        else
        {
            Debug.LogWarning($"상품 정보를 찾을 수 없습니다: {currency}");
            return 0f;
        }
    }
    IEnumerator GetRequest()
    {

        using (UnityWebRequest request = UnityWebRequest.Get(Url))
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"GET 요청 실패 ({request.responseCode}): {request.error}");
            }
            else
            {
                Debug.Log($"GET 응답 ({request.responseCode}): {request.downloadHandler.text}");
                JObject json = JObject.Parse(request.downloadHandler.text);
                CurrencyDict["Source Code"] = json["Source Code"]?.Value<float>() ?? CurrencyDict["Source Code"];
                CurrencyDict["STEW"] = json["STEW"]?.Value<float>() ?? CurrencyDict["STEW"];
                CurrencyDict["Entoropy"] = json["Entoropy"]?.Value<float>() ?? CurrencyDict["Entoropy"];
                CurrencyDict["Matholic"] = json["Matholic"]?.Value<float>() ?? CurrencyDict["Matholic"];
            }
        }
    }
}
