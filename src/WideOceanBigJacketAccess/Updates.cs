using System;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Networking;
using WideOceanBigJacketAccess.Speech;

namespace WideOceanBigJacketAccess
{
    // Once per start, asks GitHub for the newest version's number, and says so on the title
    // screen when it's newer than this one. Nothing else is sent.
    internal class Updates : MonoBehaviour
    {
        private const string ManifestUrl = "https://github.com/shaysters/wide-ocean-access/releases/latest/download/loadstone-release.json";
        private static readonly Regex VersionField = new Regex(@"""version""\s*:\s*""v?([0-9.]+)""");

        private UnityWebRequest _request;
        private string _newer;
        private bool _done;
        private float _menuSince = -1;

        private void Start()
        {
            if (!Settings.UpdateCheck.On) { _done = true; return; }
            _request = UnityWebRequest.Get(ManifestUrl);
            _request.timeout = 15;
            _request.SendWebRequest();
        }

        private void Update()
        {
            if (_done) return;
            try
            {
                if (_newer != null)
                {
                    if (!Menus.Open) { _menuSince = -1; return; }
                    if (_menuSince < 0) _menuSince = Time.unscaledTime;
                    if (Time.unscaledTime - _menuSince < 4f) return;
                    _done = true;
                    Tell.Queue(Plugin.Title + " " + _newer + " is available. Run the installer again to update.");
                    return;
                }
                if (_request == null || !_request.isDone) return;
                if (_request.isNetworkError || _request.isHttpError)
                {
                    Plugin.Log.LogInfo("Update check skipped: " + _request.error);
                    _done = true;
                    return;
                }
                Match m = VersionField.Match(_request.downloadHandler.text);
                Version latest = m.Success ? new Version(m.Groups[1].Value) : null;
                if (latest != null && latest > new Version(Plugin.Version)) _newer = m.Groups[1].Value;
                else _done = true;
            }
            catch (Exception e)
            {
                Plugin.Log.LogInfo("Update check failed: " + e.Message);
                _done = true;
            }
            finally
            {
                if (_request != null && (_done || _newer != null)) { _request.Dispose(); _request = null; }
            }
        }
    }
}
