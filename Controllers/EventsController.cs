using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using EonetModelApi.Models;
using Microsoft.Extensions.Configuration;

namespace EonetModelApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private  string connectionString;

        // Pilla la ruta de la bbdd de appSetings
        public EventsController(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("SimpleConnection")
                                ?? throw new InvalidOperationException("La cadena de conexión esta mal");
        }

        [HttpGet]
        public IEnumerable<Event> GetEvents()
        {
            var eventsList = new List<Event>();
            string sql = "SELECT events_id, events_title, events_closed FROM EVENTS;";

            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (var command = new MySqlCommand(sql, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        eventsList.Add(new Event 
                        {
                            EventId = reader.GetString("events_id"),
                            EventDate = reader.GetString("events_title"),
                            IsActive = !reader.GetBoolean("events_closed") 
                        });
                    }
                }
            }
            return eventsList;
        }


        [HttpPost]
        public IActionResult PostEvent(Event newEvent) 
        {
            newEvent.EventId ??= Guid.NewGuid().ToString();
            string sql = "INSERT INTO EVENTS (events_id, events_title, events_closed) VALUES (@id, @title, @closed)";
            
            using (var connection = new MySqlConnection(connectionString))
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", newEvent.EventId);
                command.Parameters.AddWithValue("@title", newEvent.EventDate);
                command.Parameters.AddWithValue("@closed", !newEvent.IsActive);
                
                connection.Open();
                command.ExecuteNonQuery();
            }
            return Ok(newEvent); 
        }
        
        [HttpPut("{id}")]
        public IActionResult PutEvent(string id, Event updatedEvent) 
        {
            string sql = "UPDATE EVENTS SET events_title = @title, events_closed = @closed WHERE events_id = @id";

            using (var connection = new MySqlConnection(connectionString))
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id);
                command.Parameters.AddWithValue("@title", updatedEvent.EventDate);
                command.Parameters.AddWithValue("@closed", !updatedEvent.IsActive);

                connection.Open();
                command.ExecuteNonQuery();
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteEvent(string id)
        {
            string sql = "DELETE FROM EVENTS WHERE events_id = @id";

            using (var connection = new MySqlConnection(connectionString))
            using (var command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id);
                
                connection.Open();
                command.ExecuteNonQuery();
            }
            return NoContent();
        }
    }
}