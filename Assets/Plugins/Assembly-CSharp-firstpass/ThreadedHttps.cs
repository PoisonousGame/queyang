using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Threading;

public class ThreadedHttps<T> where T : class, new()
{
	private class Singleton
	{
		internal static readonly T instance;

		static Singleton()
		{
			instance = new T();
		}
	}

	protected string serviceName;

	protected string CLIENT_KEY;

	protected string LIVE_ENDPOINT;

	private bool certFail;

	private HttpClient httpClient;

	protected int RetryCount = 3;

	protected Thread updateThread;

	protected List<byte[]> packets = new List<byte[]>();

	private EventWaitHandle _waitHandle = new AutoResetEvent(initialState: false);

	protected bool shouldQuit;

	protected bool quitOnError;

	private object _quitLock = new object();

	protected bool singleSend;

	public static T Instance => Singleton.instance;

	public bool RemoteCertificateValidationCallback(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
	{
		if (certFail)
		{
			return false;
		}
		certFail = true;
		string text = "";
		switch (sslPolicyErrors)
		{
		case SslPolicyErrors.None:
			certFail = false;
			break;
		case SslPolicyErrors.RemoteCertificateChainErrors:
		{
			certFail = false;
			for (int i = 0; i < chain.ChainStatus.Length; i++)
			{
				text = text + "[" + i + "] " + chain.ChainStatus[i].Status.ToString() + "\n";
				if (chain.ChainStatus[i].Status != X509ChainStatusFlags.RevocationStatusUnknown)
				{
					chain.ChainPolicy.RevocationFlag = X509RevocationFlag.EntireChain;
					chain.ChainPolicy.RevocationMode = X509RevocationMode.Online;
					chain.ChainPolicy.UrlRetrievalTimeout = new TimeSpan(0, 1, 0);
					chain.ChainPolicy.VerificationFlags = X509VerificationFlags.AllFlags;
					if (!chain.Build((X509Certificate2)certificate))
					{
						certFail = true;
					}
				}
			}
			break;
		}
		default:
			certFail = true;
			break;
		}
		if (certFail)
		{
			X509Certificate2 x509Certificate = new X509Certificate2(certificate);
			Debug.LogWarning(serviceName + ": " + sslPolicyErrors.ToString() + "\n" + text + "\n" + x509Certificate.ToString());
		}
		return !certFail;
	}

	private HttpClient GetOrCreateHttpClient()
	{
		if (httpClient == null)
		{
			HttpClientHandler handler = new HttpClientHandler
			{
				AllowAutoRedirect = false,
				ServerCertificateCustomValidationCallback = (HttpRequestMessage message, X509Certificate2 cert, X509Chain chain, SslPolicyErrors errors) => RemoteCertificateValidationCallback(message, cert, chain, errors)
			};
			httpClient = new HttpClient(handler);
		}
		return httpClient;
	}

	public void Start()
	{
		if (updateThread != null)
		{
			End();
		}
		if (!certFail)
		{
			packets = new List<byte[]>();
			shouldQuit = false;
			updateThread = new Thread(SendData);
			updateThread.Start();
		}
	}

	public void End()
	{
		Quit();
		if (updateThread != null)
		{
			if (updateThread != Thread.CurrentThread && !updateThread.Join(TimeSpan.FromSeconds(2.0)))
			{
				updateThread.Abort();
			}
			updateThread = null;
		}
	}

	protected virtual void OnReplyRecieved(HttpResponseMessage response)
	{
	}

	protected string Send(byte[] byteArray, bool isForce = false)
	{
		HttpClient orCreateHttpClient = GetOrCreateHttpClient();
		string text = "";
		int num = 0;
		while (true)
		{
			try
			{
				string requestUri = "https://" + LIVE_ENDPOINT;
				ByteArrayContent byteArrayContent = new ByteArrayContent(byteArray);
				byteArrayContent.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
				HttpResponseMessage result = orCreateHttpClient.PostAsync(requestUri, byteArrayContent).Result;
				text = result.ReasonPhrase;
				if (result.StatusCode != HttpStatusCode.OK)
				{
					string result2 = result.Content.ReadAsStringAsync().Result;
					text = serviceName + ": Server Responded with Status: [" + text + "] Response: " + result2;
				}
				else
				{
					OnReplyRecieved(result);
				}
				result.Dispose();
			}
			catch (Exception ex)
			{
				if (shouldQuit)
				{
					continue;
				}
				if (certFail)
				{
					Debug.LogWarning(serviceName + ": Cert fail, quitting");
					try
					{
						OnReplyRecieved(null);
					}
					catch
					{
					}
					QuitOnError();
					break;
				}
				num++;
				if (num > RetryCount)
				{
					text = DateTime.Now.ToLongTimeString() + " " + serviceName + ": Max Retries (" + RetryCount + ") reached. Disabling " + serviceName + "...";
					Debug.LogWarning(text);
					try
					{
						OnReplyRecieved(null);
					}
					catch
					{
					}
					QuitOnError();
					break;
				}
				string message = ex.Message;
				string stackTrace = ex.StackTrace;
				TimeSpan timeout = TimeSpan.FromSeconds(Math.Pow(2.0, num + 3));
				text = DateTime.Now.ToLongTimeString() + " " + serviceName + ": Exception (retrying in " + timeout.TotalSeconds + " seconds): " + message + "\n" + stackTrace;
				Debug.LogWarning(text);
				if (isForce)
				{
					Debug.LogWarning(ex.StackTrace);
					break;
				}
				Thread.Sleep(timeout);
				continue;
			}
			break;
		}
		return text;
	}

	protected bool ShouldQuit()
	{
		bool flag = false;
		lock (_quitLock)
		{
			return (shouldQuit && packets.Count == 0) || quitOnError;
		}
	}

	protected void QuitOnError()
	{
		lock (_quitLock)
		{
			quitOnError = true;
			shouldQuit = true;
		}
	}

	protected void Quit()
	{
		lock (_quitLock)
		{
			shouldQuit = true;
		}
	}

	protected byte[] GetPacket()
	{
		byte[] result = null;
		lock (packets)
		{
			if (packets.Count > 0)
			{
				result = packets[0];
				packets.RemoveAt(0);
			}
		}
		return result;
	}

	protected void PutPacket(byte[] packet, bool infront = false)
	{
		lock (packets)
		{
			if (infront)
			{
				packets.Insert(0, packet);
				return;
			}
			packets.Add(packet);
			_waitHandle.Set();
		}
	}

	public void ForceSendData()
	{
		for (byte[] packet = GetPacket(); packet != null; packet = GetPacket())
		{
			if (Send(packet, isForce: true) != "OK")
			{
				PutPacket(packet, infront: true);
				break;
			}
		}
	}

	protected void SendData()
	{
		while (!ShouldQuit())
		{
			byte[] packet = GetPacket();
			if (packet != null)
			{
				if (Send(packet) != "OK")
				{
					PutPacket(packet, infront: true);
				}
			}
			else
			{
				_waitHandle.WaitOne();
			}
			if (singleSend)
			{
				break;
			}
		}
	}
}
