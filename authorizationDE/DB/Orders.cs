namespace authorizationDE.DB
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Orders
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ID { get; set; }

        public int CustomerID { get; set; }

        public int IDProducts { get; set; }

        public double Quantity { get; set; }

        public double Total { get; set; }

        public int UserID { get; set; }

        public virtual Customer Customer { get; set; }

        public virtual Products Products { get; set; }

        public virtual Users Users { get; set; }
    }
}
