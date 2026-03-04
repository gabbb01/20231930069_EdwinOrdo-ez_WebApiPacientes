using ApiPacientes.Entities;

namespace ApiPacientes.Features.Pacientes
{
    public class PacientesAppService
    {
        private List<Paciente> pacientes = new List<Paciente>();
        private PacientesDomainService domain;
        public PacientesAppService()
        {
            Paciente paciente1 = new Paciente();
            paciente1.Id = 1;
            paciente1.Nombre = "Leo Messi";
            paciente1.NumeroIdentidad = "0301-1987-00010";
            paciente1.FechaNacimiento = new DateTime(1987, 6, 24);
            paciente1.Telefono = "87690461";
            pacientes.Add(paciente1);


            Paciente paciente2 = new Paciente();
            paciente2.Id = 2;
            paciente2.Nombre = "Edwin Ordoñez";
            paciente2.NumeroIdentidad = "0301-2006-00846";
            paciente2.FechaNacimiento = new DateTime(2005, 4, 9);
            paciente2.Telefono = "33507137";
            pacientes.Add(paciente2);


            Paciente paciente3 = new Paciente();
            paciente3.Id = 3;
            paciente3.Nombre = "Pedro Gonzalez";
            paciente3.NumeroIdentidad = "0301-2002-00008";
            paciente3.FechaNacimiento = new DateTime(2002, 8, 25);
            paciente3.Telefono = "89325485";
            pacientes.Add(paciente3);

            domain = new PacientesDomainService();
        }

        public List<Paciente> ObtenerJugadores()
        {
            return pacientes;
        }

        public void GuadarPaciente(Paciente paciente)
        {
            if (domain.GuardarPaciente(paciente))
            {
                return;
            }
            pacientes.Add(paciente);
        }

        public void ActualizarPaciente(Paciente paciente)
        {
            Paciente? pacienteExistente =
                pacientes.Where(x => x.Id == paciente.Id).FirstOrDefault();

            if (pacienteExistente == null)
            {
                return;
            }
            pacienteExistente.Nombre = paciente.Nombre;
            pacienteExistente.NumeroIdentidad = paciente.NumeroIdentidad;
            pacienteExistente.FechaNacimiento = paciente.FechaNacimiento;
            pacienteExistente.Telefono = paciente.Telefono;
        }

        public void EliminarPaciente(int id)
        {
            pacientes.RemoveAll(x => x.Id == id);
        }

    }         
}
