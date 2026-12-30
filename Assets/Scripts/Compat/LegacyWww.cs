using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Stand-in for the UnityEngine.WWW type removed in Unity 6.
/// Existing request code yields on it and reads text, bytes, and error.
/// </summary>
public class WWW : CustomYieldInstruction, IDisposable
{
	readonly UnityWebRequest request;
	readonly string requestUrl;

	public WWW(string url)
	{
		requestUrl = url ?? string.Empty;
		request = UnityWebRequest.Get(requestUrl);
		request.SendWebRequest();
	}

	public WWW(string url, WWWForm form)
	{
		requestUrl = url ?? string.Empty;
		request = UnityWebRequest.Post(requestUrl, form);
		request.SendWebRequest();
	}

	public WWW(string url, byte[] postData, Hashtable headers)
	{
		requestUrl = url ?? string.Empty;
		request = new UnityWebRequest(requestUrl, UnityWebRequest.kHttpVerbPOST);
		request.uploadHandler = new UploadHandlerRaw(postData ?? Array.Empty<byte>());
		request.downloadHandler = new DownloadHandlerBuffer();
		request.disposeUploadHandlerOnDispose = true;
		request.disposeDownloadHandlerOnDispose = true;
		CopyHeaders(headers);
		request.SendWebRequest();
	}

	public string url
	{
		get { return requestUrl; }
	}

	public AssetBundle assetBundle
	{
		get
		{
			if (request != null && request.isDone && request.downloadHandler is DownloadHandlerAssetBundle)
				return DownloadHandlerAssetBundle.GetContent(request);
			return null;
		}
	}

	public Dictionary<string, string> responseHeaders
	{
		get
		{
			if (request == null)
				return new Dictionary<string, string>();
			Dictionary<string, string> headers = request.GetResponseHeaders();
			return headers ?? new Dictionary<string, string>();
		}
	}

	public override bool keepWaiting
	{
		get { return request != null && !request.isDone; }
	}

	public string error
	{
		get
		{
			if (request == null || !request.isDone)
				return null;
			if (request.result == UnityWebRequest.Result.Success)
				return null;
			return string.IsNullOrEmpty(request.error) ? request.result.ToString() : request.error;
		}
	}

	public string text
	{
		get { return request != null && request.downloadHandler != null ? request.downloadHandler.text : string.Empty; }
	}

	public byte[] bytes
	{
		get { return request != null && request.downloadHandler != null ? request.downloadHandler.data : Array.Empty<byte>(); }
	}

	public bool isDone
	{
		get { return request == null || request.isDone; }
	}

	public void Dispose()
	{
		if (request != null)
			request.Dispose();
	}

	void CopyHeaders(Hashtable headers)
	{
		if (headers == null)
			return;
		foreach (DictionaryEntry entry in headers)
		{
			if (entry.Key == null || entry.Value == null)
				continue;
			request.SetRequestHeader(entry.Key.ToString(), entry.Value.ToString());
		}
	}
}

/// <summary>
/// No-op stand-in for Application.ExternalEval / ExternalCall removed in Unity 6.
/// Keeps legacy Facebook and Oddz WebPlayer call sites compiling.
/// </summary>
public static class LegacyWebPlayer
{
	public static void Eval(string script)
	{
	}

	public static void Call(string functionName, params object[] args)
	{
	}
}
