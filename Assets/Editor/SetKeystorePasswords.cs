using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class SetKeystorePasswords
{
    static SetKeystorePasswords()
    {
        // Solo establecer si no están ya definidas; nunca desde literales versionados.
        string keystorePass = System.Environment.GetEnvironmentVariable("MATATIEMPO_KEYSTORE_PASS");
        if (!string.IsNullOrEmpty(keystorePass) && string.IsNullOrEmpty(PlayerSettings.Android.keystorePass))
        {
            PlayerSettings.Android.keystorePass = keystorePass;
        }
        string keyaliasPass = System.Environment.GetEnvironmentVariable("MATATIEMPO_KEYALIAS_PASS");
        if (!string.IsNullOrEmpty(keyaliasPass) && string.IsNullOrEmpty(PlayerSettings.Android.keyaliasPass))
        {
            PlayerSettings.Android.keyaliasPass = keyaliasPass;
        }
        PlayerSettings.Android.useCustomKeystore = true;
    }
}
