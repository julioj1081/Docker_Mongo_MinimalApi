using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MinimalApiMongo.Models
{
    public class Usuarios
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string _id { get; set; }

        public int id { get; set; }

        public string name { get; set; }

        public int age { get; set; }

        public Hobbies hobbies { get; set; }
    }

    public class Hobbies
    {
        public List<string> indoor { get; set; }

        public List<string> outdoor { get; set; }
    }
}