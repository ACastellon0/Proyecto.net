namespace TiendaDeRopa.Models
{
    public class AsignarRolViewModel
    {
        public string UserId { get; set; }
        public string Email { get; set; }
        public List<string> RolesDisponibles { get; set; }
        public List<string> RolesAsignados { get; set; }
        public string RolSeleccionado { get; set; }
    }
}