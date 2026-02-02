using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Modo_Administrador_Sistema_Belleza.Models
{
    [MetadataType(typeof(Productos_Validation))]
    public partial class Productos
    {
        // Esta clase une el modelo generado con las validaciones de abajo
    }

    public class Productos_Validation
    {
        [Required(ErrorMessage = "El nombre del producto es obligatorio.", AllowEmptyStrings = false)]
        [StringLength(150, ErrorMessage = "El nombre no puede exceder los 150 caracteres.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria.", AllowEmptyStrings = false)]
        [DataType(DataType.MultilineText)]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "La marca es obligatoria.", AllowEmptyStrings = false)]
        [StringLength(100, ErrorMessage = "La marca no puede exceder los 100 caracteres.")]
        public string Marca { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio.")]
        [Range(0.01, 999999.99, ErrorMessage = "El precio debe ser un número mayor a 0.")]
        [DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "El stock es obligatorio.")]
        [Range(0, 10000, ErrorMessage = "El stock debe ser un número entero entre 0 y 10,000.")]
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "El stock solo permite números enteros.")]
        public int Stock { get; set; }

        [Required(ErrorMessage = "La URL de la imagen es obligatoria (Supabase).", AllowEmptyStrings = false)]
        public string ImagenUrl { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una categoría.")]
        public int CategoriaID { get; set; }

        [Display(Name = "Estado")]
        public Nullable<bool> Activo { get; set; }
    }
}