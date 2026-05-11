using BrowserLink.Models;
using Newtonsoft.Json;
using System.IO;
using System.Text;

namespace BrowserLink.Services;

public class DataService
{
    private readonly string _appDataPath;
    private readonly string _documentsPath;
    private readonly string _linksPath;
    private readonly string _settingsPath;
    private readonly string _outputPath;

    public DataService()
    {
        _appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\BrowserLink";
        _documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "\\obs-browserlink";
        _linksPath = _appDataPath + "\\links.json";
        _settingsPath = _appDataPath + "\\settings.json";
        _outputPath = _documentsPath + "\\output.html";

        Directory.CreateDirectory(_appDataPath);
        Directory.CreateDirectory(_documentsPath);
    }

    public string GetOutputPath() => _outputPath;

    public string GetOutputUrl() => "file:///" + _outputPath.Replace("\\", "/");

    public List<LinkItem> LoadLinks()
    {
        if (File.Exists(_linksPath))
        {
            var json = File.ReadAllText(_linksPath);
            return JsonConvert.DeserializeObject<List<LinkItem>>(json) ?? new List<LinkItem>();
        }
        return new List<LinkItem>();
    }

    public void SaveLinks(List<LinkItem> links)
    {
        var json = JsonConvert.SerializeObject(links, Formatting.Indented);
        File.WriteAllText(_linksPath, json);
    }

    public AppSettings LoadSettings()
    {
        if (File.Exists(_settingsPath))
        {
            var json = File.ReadAllText(_settingsPath);
            return JsonConvert.DeserializeObject<AppSettings>(json) ?? new AppSettings();
        }
        return new AppSettings();
    }

    public void SaveSettings(AppSettings settings)
    {
        var json = JsonConvert.SerializeObject(settings, Formatting.Indented);
        File.WriteAllText(_settingsPath, json);
    }

    public void SaveHtml(string html)
    {
        File.WriteAllText(_outputPath, html, Encoding.UTF8);
    }

    public string GenerateHtml(List<LinkItem> links)
    {
        var enabledLinks = links.Where(l => l.Enabled).ToList();
        var sb = new StringBuilder();
        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html lang=\"en\">");
        sb.AppendLine("<head>");
        sb.AppendLine("  <meta charset=\"UTF-8\">");
        sb.AppendLine("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\">");
        sb.AppendLine("  <title>BrowserLink Output</title>");
        sb.AppendLine("  <style>");
        sb.AppendLine("    * { margin: 0; padding: 0; box-sizing: border-box; }");
        sb.AppendLine("    html, body { width: 100%; height: 100%; overflow: hidden; background: transparent; }");
        sb.AppendLine("    #widgets { position: relative; width: 100%; height: 100%; }");
        sb.AppendLine("    iframe { position: absolute; top: 0; left: 0; width: 100%; height: 100%; border: none; opacity: 0; transition: opacity 0.3s; pointer-events: none; }");
        sb.AppendLine("    iframe.active { opacity: 1; pointer-events: auto; }");
        sb.AppendLine("  </style>");
        sb.AppendLine("</head>");
        sb.AppendLine("<body>");
        sb.AppendLine("  <div id=\"widgets\">");

        for (int i = 0; i < enabledLinks.Count; i++)
        {
            var link = enabledLinks[i];
            sb.AppendLine($"    <iframe src=\"{link.Url}\" id=\"widget-{link.Id}\" data-index=\"{i}\" allow=\"autoplay; encrypted-media\"></iframe>");
        }

        sb.AppendLine("  </div>");
        sb.AppendLine("  <script>");
        sb.AppendLine("    const widgets = document.querySelectorAll('iframe');");
        sb.AppendLine("    let currentIndex = 0;");
        sb.AppendLine("    const displayTime = 8000;");
        sb.AppendLine("    function showWidget(index) {");
        sb.AppendLine("      widgets.forEach((w, i) => w.classList.toggle('active', i === index));");
        sb.AppendLine("      currentIndex = index;");
        sb.AppendLine("    }");
        sb.AppendLine("    function reloadWidget(index) {");
        sb.AppendLine("      let w = widgets[index];");
        sb.AppendLine("      if (w) { w.src = w.src.split('?')[0] + '?r=' + Date.now(); }");
        sb.AppendLine("    }");
        sb.AppendLine("    setInterval(() => {");
        sb.AppendLine("      let next = (currentIndex + 1) % widgets.length;");
        sb.AppendLine("      showWidget(next);");
        sb.AppendLine("    }, displayTime);");
        sb.AppendLine("    window.addEventListener('message', (e) => {");
        sb.AppendLine("      if (e.data && e.data.widgetIndex !== undefined) {");
        sb.AppendLine("        let idx = e.data.widgetIndex;");
        sb.AppendLine("        reloadWidget(idx);");
        sb.AppendLine("        showWidget(idx);");
        sb.AppendLine("      }");
        sb.AppendLine("    });");
        sb.AppendLine("    if (widgets.length > 0) showWidget(0);");
        sb.AppendLine("  </script>");
        sb.AppendLine("</body>");
        sb.AppendLine("</html>");

        return sb.ToString();
    }

    public void OpenOutputFolder()
    {
        System.Diagnostics.Process.Start("explorer.exe", _documentsPath);
    }

    public string? ExportJson(List<LinkItem> links, AppSettings settings)
    {
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            FileName = "browserlink-export.json",
            Filter = "JSON|*.json"
        };

        if (dialog.ShowDialog() == true)
        {
            var data = new { links, settings };
            var json = JsonConvert.SerializeObject(data, Formatting.Indented);
            File.WriteAllText(dialog.FileName, json);
            return dialog.FileName;
        }
        return null;
    }

    public (List<LinkItem>? links, AppSettings? settings) ImportJson()
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Filter = "JSON|*.json"
        };

        if (dialog.ShowDialog() == true)
        {
            var json = File.ReadAllText(dialog.FileName);
            dynamic? data = JsonConvert.DeserializeObject(json);
            if (data != null)
            {
                var links = data.links != null ? JsonConvert.DeserializeObject<List<LinkItem>>(data.links.ToString()) : null;
                var settings = data.settings != null ? JsonConvert.DeserializeObject<AppSettings>(data.settings.ToString()) : null;
                return (links, settings);
            }
        }
        return (null, null);
    }
}