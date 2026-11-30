using UnityEngine;
using System.Collections.Generic;
using System.Text;
using System;

public static class LanguageSplit
{
    public static Dictionary<Language, Dictionary<string, string>> LoadCSV(string sheet, string source)
    {
        var codex = new Dictionary<Language, Dictionary<string, string>>();

        var langColumn = new Dictionary<int, Language>();
        var idColumn = 0;

        var rows = ParseCSV(sheet);

        bool firstLine = true;

        foreach(var cells in rows)
        {
            if (firstLine)
            {
                firstLine = false;

                for (int i = 0; i < cells.Count; i++)
                {
                    var header = cells[i].Trim().Trim('﻿');

                    // La columna ID no es un idioma: la guardamos aparte y seguimos
                    if (header.Contains("ID"))
                    {
                        idColumn = i;
                        continue;
                    }

                    try
                    {
                        langColumn[i] = (Language)Enum.Parse(typeof(Language), header);
                    }
                    catch (Exception e)
                    {
                        Debug.LogError($"Source: {source}");
                        Debug.LogError(e.ToString());
                        continue;
                    }

                    if (!codex.ContainsKey(langColumn[i]))
                    {
                        codex[langColumn[i]] = new Dictionary<string, string>();
                    }
                }
                continue;
            }

            if (idColumn >= cells.Count) continue;

            var id = cells[idColumn].Trim();
            if (id.Length == 0) continue;

            for (int i = 0; i < cells.Count; i++)
            {
                if (i == idColumn) continue;

                if (!langColumn.ContainsKey(i)) continue;

                codex[langColumn[i]][id] = cells[i];
            }
        }
        return codex;
    }

    /// <summary>
    /// Parser de CSV que respeta las comillas: una celda entre comillas puede tener comas,
    /// saltos de linea y comillas dobles ("") adentro. Google Sheets exporta asi las
    /// celdas con texto largo, por eso un simple Split(',') las rompe.
    /// </summary>
    static List<List<string>> ParseCSV(string text)
    {
        var rows = new List<List<string>>();
        var row = new List<string>();
        var cell = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < text.Length && text[i + 1] == '"') { cell.Append('"'); i++; }
                    else inQuotes = false;
                }
                else if (c != '\r') cell.Append(c);
            }
            else if (c == '"') inQuotes = true;
            else if (c == ',') { row.Add(cell.ToString()); cell.Length = 0; }
            else if (c == '\n' || c == '\r')
            {
                if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n') i++;
                row.Add(cell.ToString());
                cell.Length = 0;
                if (row.Count > 1 || row[0].Length > 0) rows.Add(row); // ignora lineas vacias
                row = new List<string>();
            }
            else cell.Append(c);
        }

        if (cell.Length > 0 || row.Count > 0)
        {
            row.Add(cell.ToString());
            rows.Add(row);
        }
        return rows;
    }
}
