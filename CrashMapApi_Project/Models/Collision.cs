using NetTopologySuite.Geometries;
using System.ComponentModel.DataAnnotations.Schema;

namespace CrashMapMvc.Models
{
    public class Collision
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("latitude")]
        public double Latitude { get; set; }

        [Column("longitude")]
        public double Longitude { get; set; }

        [Column("location")]
        public string Location { get; set; }

        [Column("municipality")]
        public string Municipality { get; set; }

        [Column("crash_type")]
        public string CrashType { get; set; }

        [Column("month")]
        public string Month { get; set; }

        [Column("year")]
        public int Year { get; set; }

        [Column("crash_count")]
        public int CrashCount { get; set; }

        [Column("geom")]
        public Geometry Geom { get; set; }
    }
}
