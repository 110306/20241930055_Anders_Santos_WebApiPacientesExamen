namespace PacientesApi.Repositories
{
    using PacientesApi.Models;

    public interface IPacienteRepository
    {
        List<Paciente> GetAll();
        Paciente GetById(int id);
        void Add(Paciente paciente);
        void Update(Paciente paciente);
        void Delete(int id);
    }
}