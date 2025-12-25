namespace FavoriteProperty.Data
{
    public class FavoriteStore
    {
        private static readonly Dictionary<string, HashSet<string>> _favorites = new();

        public static HashSet<string> Get(string userId)
        {
            if (!_favorites.ContainsKey(userId))
                _favorites[userId] = new HashSet<string>();

            return _favorites[userId];
        }

        public static bool Toggle(string userId, string propertyId)
        {
            var favs = Get(userId);

            if (favs.Contains(propertyId))
            {
                favs.Remove(propertyId);
                return false;
            }

            favs.Add(propertyId);
            return true;
        }
    }
}
