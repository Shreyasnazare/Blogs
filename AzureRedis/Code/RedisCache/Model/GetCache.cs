namespace RedisCache.Model
{
    public class GetCacheReq
    {
        public int key { get; set; }        
    }

    public class GetCacheRes
    {
        public string value { get; set; }
    }
}
