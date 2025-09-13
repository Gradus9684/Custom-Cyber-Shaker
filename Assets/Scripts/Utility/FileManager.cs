using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SFB;

public class FileManager
{
    private static ExtensionFilter[] imageFilter = new [] {
        new ExtensionFilter("Image Files", "png", "jpg", "jpeg" ),
    };

    public static Sprite BuildSpriteFromPath(string path)
    {
        if (string.IsNullOrEmpty(path) || !System.IO.File.Exists(path))
        {
            Debug.LogError("Invalid image path: " + path);
            return null;
        }

        byte[] fileData = System.IO.File.ReadAllBytes(path);
        Texture2D tex = new Texture2D(2, 2);
        tex.name = System.IO.Path.GetFileNameWithoutExtension(path);
        if (tex.LoadImage(fileData))
        {
            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
            sprite.name = tex.name;
            return sprite;
        }
        else
        {
            Debug.LogError("Failed to load image from path: " + path);
            return null;
        }
    }

    public static Sprite GetSpriteFromFileDialog()
    {
        string path = StandaloneFileBrowser.OpenFilePanel("Open File", "", imageFilter, false)?[0];
        if (string.IsNullOrEmpty(path))
        {
            Debug.Log("No file selected.");
            return null;
        }

        return BuildSpriteFromPath(path);
    }

    public static List<Sprite> GetSpritesFromFileDialog()
    {
        string[] paths = StandaloneFileBrowser.OpenFilePanel("Open File", "", imageFilter, true);
        if (paths == null || paths.Length == 0)
        {
            Debug.Log("No files selected.");
            return null;
        }
        List<Sprite> sprites = new List<Sprite>();
        foreach (string path in paths)
        {
            Sprite sprite = BuildSpriteFromPath(path);
            if (sprite != null)
            {
                sprites.Add(sprite);
            }
        }

        return sprites;
    }
}
