namespace API;

static public class LoadSecret
{
    static public bool GetSecretFromFileEnvName(string secretFilePathEnv, out string secret)
    {
        secret = string.Empty;
        var secretFilePath = Environment.GetEnvironmentVariable(secretFilePathEnv);
        if (string.IsNullOrEmpty(secretFilePath)) return false;
        return GetSecretFromFilePath(secretFilePath, out secret);
    }

    static public bool GetSecretFromFilePath(string secretFilePath, out string secret)
    {
        secret = string.Empty;
        if (!File.Exists(secretFilePath)) return false;
        secret = File.ReadAllText(secretFilePath);
        if (string.IsNullOrEmpty(secret)) return false;
        return true;
    }
}
