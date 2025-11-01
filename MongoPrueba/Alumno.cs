using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using MongoDB.Driver;

namespace MongoPrueba
{
    internal class Alumno
    {
        private readonly IMongoCollection<Alumno> _collection;

        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("matricula")]
        public string Matricula { get; set; }

        [BsonElement("nombre")]
        public string Nombre { get; set; }

        public Alumno()
        {
            MongoClient client = new MongoClient("mongodb://localhost:27017");
            IMongoDatabase database = client.GetDatabase("escuela");

            _collection = database.GetCollection<Alumno>("alumnos");

        }

        public void Agregar(Alumno alumno)
        {
            _collection.InsertOne(alumno);
        }

        public List<Alumno> ObtenerTodos()
        {
            List<Alumno> alumnos = _collection.Find(x => true).ToList();
            return alumnos;
        }
    }
}
