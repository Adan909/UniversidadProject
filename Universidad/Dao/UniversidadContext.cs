using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Universidad.models;

namespace Universidad.Dao
{
    public class UniversidadContext : DbContext
    {
        public UniversidadContext():base("name = Conexión Universidad") { }

        public DbSet<Carrera> Carreras { get; set; }
    }
}
