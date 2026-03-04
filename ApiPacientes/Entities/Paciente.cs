//Crear una entidad para los pacientes con la siguiente estructura: Id, NombreCompleto,
//NumeroIdentidad, FechaNacimiento, Telefono, Activo.


namespace ApiPacientes.Entities
{
    public class Paciente
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string NumeroIdentidad { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Telefono { get; set; }
    }
}
