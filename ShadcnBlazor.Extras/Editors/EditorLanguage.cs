namespace ShadcnBlazor.Extras.Editors;

/// <summary>
/// Syntax-highlighting languages supported by the <c>Editor</c> component. When not <c>None</c>,
/// the member name is passed to the CodeMirror adapter lowercased (e.g. <c>csharp</c>).
/// </summary>
public enum EditorLanguage
{
    /// <summary>
    /// Disables syntax highlighting; no language is passed to the CodeMirror adapter.
    /// </summary>
    None = 0,
    /// <summary>
    /// JavaScript.
    /// </summary>
    Javascript = 1,
    /// <summary>
    /// HTML.
    /// </summary>
    Html = 2,
    /// <summary>
    /// JSON.
    /// </summary>
    Json = 3,
    /// <summary>
    /// SQL.
    /// </summary>
    Sql = 4,
    /// <summary>
    /// YAML.
    /// </summary>
    Yaml = 5,
    /// <summary>
    /// PHP.
    /// </summary>
    Php = 6,
    /// <summary>
    /// XML.
    /// </summary>
    Xml = 7,
    /// <summary>
    /// Python.
    /// </summary>
    Python = 8,
    /// <summary>
    /// CSS.
    /// </summary>
    Css = 9,
    /// <summary>
    /// Shell.
    /// </summary>
    Shell = 10,
    /// <summary>
    /// Dockerfile.
    /// </summary>
    Dockerfile = 11,
    /// <summary>
    /// Go.
    /// </summary>
    Go = 12,
    /// <summary>
    /// Lua.
    /// </summary>
    Lua = 13,
    /// <summary>
    /// Properties.
    /// </summary>
    Properties = 14,
    /// <summary>
    /// C#.
    /// </summary>
    Csharp = 15,
    /// <summary>
    /// Nix.
    /// </summary>
    Nix = 16
}