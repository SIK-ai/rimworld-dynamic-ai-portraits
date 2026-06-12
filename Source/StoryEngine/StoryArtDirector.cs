using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;
using Verse;
using RimWorld;

namespace AIPortraits.StoryEngine
{
    public static class StoryArtDirector
    {
        public static void ProcessStoryResponse(string jsonResponse)
        {
            try
            {
                // Basic JSON parsing (using string splitting/Regex to avoid adding large JSON deps to C# 5)
                string novelText = ExtractJsonValue(jsonResponse, "novel_chapter");
                
                string docsDir = System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments);
                string storyDir = Path.Combine(docsDir, "RimWorld Portraits", "Storybooks");
                if (!Directory.Exists(storyDir)) Directory.CreateDirectory(storyDir);

                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string storyFile = Path.Combine(storyDir, "Story_" + timestamp + ".md");

                Vector2 longLat = Vector2.zero;
                if (Find.CurrentMap != null)
                {
                    longLat = Find.WorldGrid.LongLatOf(Find.CurrentMap.Tile);
                }
                else if (Find.Maps.Count > 0)
                {
                    longLat = Find.WorldGrid.LongLatOf(Find.Maps[0].Tile);
                }

                string dateStr = GenDate.DateFullStringAt(GenTicks.TicksAbs, longLat);

                using (StreamWriter writer = new StreamWriter(storyFile, true))
                {
                    writer.WriteLine("# RimWorld Chronicle - " + dateStr);
                    writer.WriteLine();
                    writer.WriteLine(novelText);
                    writer.WriteLine();
                }

                if (AIPortraitsMod.settings.storyIncludeComicPanels)
                {
                    GenerateComicPanels(jsonResponse, storyFile);
                }

                if (Prefs.DevMode)
                    Log.Message("[Story Engine] Story chapter written to: " + storyFile);
            }
            catch (Exception ex)
            {
                Log.Error("[Story Engine] Failed to process story response: " + ex.Message);
            }
        }

        private static void GenerateComicPanels(string json, string storyFile)
        {
            // Simple extraction of panels array
            int panelsStart = json.IndexOf("\"comic_panels\"");
            if (panelsStart == -1) return;

            int panelIndex = 1;
            string storyDir = Path.GetDirectoryName(storyFile);
            
            // Loop through all "scene_description" fields in the json string
            int searchIdx = panelsStart;
            string searchKey = "\"scene_description\"";
            
            while (true)
            {
                int keyIdx = json.IndexOf(searchKey, searchIdx);
                if (keyIdx == -1) break;

                searchIdx = keyIdx + searchKey.Length;

                int colonIdx = json.IndexOf(':', keyIdx + searchKey.Length);
                if (colonIdx == -1) continue;

                int valueStart = json.IndexOf('"', colonIdx + 1);
                if (valueStart == -1) continue;

                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                bool escaped = false;
                bool foundEnd = false;
                for (int i = valueStart + 1; i < json.Length; i++)
                {
                    char c = json[i];
                    if (escaped)
                    {
                        if (c == 'n') sb.Append('\n');
                        else if (c == 't') sb.Append('\t');
                        else if (c == 'r') sb.Append('\r');
                        else if (c == 'b') sb.Append('\b');
                        else if (c == 'f') sb.Append('\f');
                        else sb.Append(c);
                        escaped = false;
                    }
                    else if (c == '\\')
                    {
                        escaped = true;
                    }
                    else if (c == '"')
                    {
                        foundEnd = true;
                        searchIdx = i + 1;
                        break;
                    }
                    else
                    {
                        sb.Append(c);
                    }
                }

                if (!foundEnd) break;

                string scene = sb.ToString().Replace("\n", " ");
                string fullPrompt = scene + ", comic book panel, graphic novel illustration, " + AIPortraitsMod.settings.manhwaStylePrompt;

                // Queue the image generation
                string panelId = "Panel_" + panelIndex;
                if (Prefs.DevMode)
                    Log.Message("[Story Engine] Queueing Panel: " + fullPrompt);
                
                // We don't have a state for the panel, so we pass a dummy or null state
                AsyncAIClient.QueueCustomGeneration(fullPrompt, AIPortraitsMod.settings, null, null, (tex, bytes, prompt, err) => 
                {
                    try
                    {
                        if (bytes != null && err == null)
                        {
                            string imgPath = storyFile.Replace(".md", "_" + panelId + ".png");
                            File.WriteAllBytes(imgPath, bytes);

                            // Append to story file
                            File.AppendAllText(storyFile, string.Format("\n![{0}]({1})\n", panelId, Path.GetFileName(imgPath)));
                        }
                    }
                    finally
                    {
                        if (tex != null) UnityEngine.Object.Destroy(tex);
                    }
                });
                panelIndex++;
            }
        }

        private static string ExtractJsonValue(string json, string key)
        {
            if (string.IsNullOrEmpty(json)) return "";
            string searchKey = "\"" + key + "\"";
            int keyIdx = json.IndexOf(searchKey);
            if (keyIdx == -1) return "";

            int colonIdx = json.IndexOf(':', keyIdx + searchKey.Length);
            if (colonIdx == -1) return "";

            int valueStart = json.IndexOf('"', colonIdx + 1);
            if (valueStart == -1) return "";

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            bool escaped = false;
            for (int i = valueStart + 1; i < json.Length; i++)
            {
                char c = json[i];
                if (escaped)
                {
                    if (c == 'n') sb.Append('\n');
                    else if (c == 't') sb.Append('\t');
                    else if (c == 'r') sb.Append('\r');
                    else if (c == 'b') sb.Append('\b');
                    else if (c == 'f') sb.Append('\f');
                    else sb.Append(c);
                    escaped = false;
                }
                else if (c == '\\')
                {
                    escaped = true;
                }
                else if (c == '"')
                {
                    // End of string
                    return sb.ToString();
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }
    }
}
