using System.Collections.Generic;
using System.Data.Entity;

namespace MVCEventCal.Models
{
    public class EventDBContext : DbContext
    {
        public EventDBContext() : base("EventDBContext")
        {
        }

        public DbSet<Event> Events { get; set; }
    }
}