namespace Kurs.WebApi
{
    internal struct EndRouteKey : IComparable<EndRouteKey>
    {
        public EndRouteKey(string methodName, HttpMethod method)
        {
            MethodName = methodName;
            HttpMethod = method;
        }

        public string MethodName { get; }
        public HttpMethod HttpMethod { get; }


        public int CompareTo(EndRouteKey other)
        {
            int compareResult = MethodName.CompareTo(other.MethodName);
            if (compareResult != 0)
                return HttpMethod.Method.CompareTo(other.HttpMethod.Method);
            return 0;
        }

    }
}
