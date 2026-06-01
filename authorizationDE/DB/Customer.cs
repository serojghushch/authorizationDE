namespace authorizationDE.DB
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Customer")]
    public partial class Customer
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ID { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; }

        public double? INN { get; set; }

        [Required]
        [StringLength(255)]
        public string Addres { get; set; }

        public double Phone { get; set; }

        public bool Salesman { get; set; }

        public bool Buyer { get; set; }

        public virtual Orders Orders { get; set; }
    }
}
