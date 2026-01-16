namespace MiniHttp.Server
{
    public static class RouteMatcher
    {
        public static bool MatchPath(string template, string path, out Dictionary<string, string> parameters)
        {
            parameters = [];
            var templateParts = template.Trim('/').Split('/');
            var pathParts = path.Trim('/').Split('/');

            if (templateParts.Length != pathParts.Length) return false;

            for (int i = 0; i < templateParts.Length; i++)
            {
                if (templateParts[i].StartsWith("{") && templateParts[i].EndsWith("}"))
                {
                    string key = templateParts[i].Trim('{', '}');
                    parameters[key] = pathParts[i];
                }
                else if (templateParts[i] != pathParts[i])
                {
                    return false;
                }
            }

            return true;
        }
    }
}