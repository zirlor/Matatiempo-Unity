using System;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class SetKeystorePasswords
{
    static SetKeystorePasswords()
    {

        string storePass = Environment.GetEnvironmentVariable("MATATIEMPO_KEYSTORE_PASS");
        string aliasPass = Environment.GetEnvironmentVariable("MATATIEMPO_KEYALIAS_PASS");
        if (string.IsNullOrEmpty(storePass))
            throw new Exception("Falta la variable de entorno MATATIEMPO_KEYSTORE_PASS");
        if (string.IsNullOrEmpty(aliasPass))
            throw new Exception("Falta la variable de entorno MATATIEMPO_KEYALIAS_PASS");
        PlayerSettings.Android.keystoreName = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "..", "keystore", "matatiempo-upload-2026.keystore"));
        PlayerSettings.Android.keyaliasName = "matatiempo-upload";
        PlayerSettings.Android.keystorePass = storePass;
        PlayerSettings.Android.keyaliasPass = aliasPass;
        PlayerSettings.Android.useCustomKeystore = true;
}
}
