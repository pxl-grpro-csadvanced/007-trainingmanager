using Dapper;
using EmployeeTrainingManager.Domain.Entities;
using EmployeeTrainingManager.Infrastructure.Data;
using System.Data;
using System.Data.SqlClient;

namespace EmployeeTrainingManager.Infrastructure.Repositories
{
    public class EnrollmentRepository
    {
        private readonly DbConnectionFactory _connectionFactory;
        private readonly EmployeeRepository _employeeRepository;
        private readonly TrainingRepository _trainingRepository;

        public EnrollmentRepository(DbConnectionFactory connectionFactory, EmployeeRepository employeeRepository, TrainingRepository trainingRepository)
        {
            _connectionFactory = connectionFactory;
            _employeeRepository = employeeRepository;
            _trainingRepository = trainingRepository;
        }

        public async Task<IEnumerable<Enrollment>> GetAllAsync()
        {
            using (IDbConnection connection = _connectionFactory.CreateConnection())
            {
                string sql = "SELECT Id, EmployeeId, TrainingId, IsBillable FROM Enrollments";
                IEnumerable<dynamic> enrollmentData = await connection.QueryAsync<dynamic>(sql);
                List<Enrollment> enrollments = new List<Enrollment>();
                foreach (dynamic data in enrollmentData)
                {
                    Employee? employee = await _employeeRepository.GetByIdAsync((int)data.EmployeeId);
                    Training? training = await _trainingRepository.GetByIdAsync((string)data.TrainingId);
                    if (employee != null && training != null)
                    {
                        enrollments.Add(new Enrollment
                        {
                            Id = data.Id,
                            Employee = employee,
                            Training = training,
                            IsBillable = data.IsBillable
                        });
                    }
                }
                return enrollments;
            }
        }

        public async Task<Enrollment?> GetByIdAsync(int id)
        {
            using (IDbConnection connection = _connectionFactory.CreateConnection())
            {
                string sql = "SELECT Id, EmployeeId, TrainingId, IsBillable FROM Enrollments WHERE Id = @Id";
                dynamic data = await connection.QueryFirstOrDefaultAsync<dynamic>(sql, new { Id = id });
                if (data == null) return null;
                Employee? employee = await _employeeRepository.GetByIdAsync((int)data.EmployeeId);
                Training? training = await _trainingRepository.GetByIdAsync((string)data.TrainingId);
                if (employee == null || training == null) return null;
                return new Enrollment
                {
                    Id = data.Id,
                    Employee = employee,
                    Training = training,
                    IsBillable = data.IsBillable
                };
            }
        }

        public async Task<IEnumerable<Enrollment>> GetByEmployeeIdAsync(int employeeId)
        {
            using (IDbConnection connection = _connectionFactory.CreateConnection())
            {
                string sql = "SELECT Id, EmployeeId, TrainingId, IsBillable FROM Enrollments WHERE EmployeeId = @EmployeeId";
                IEnumerable<dynamic> enrollmentData = await connection.QueryAsync<dynamic>(sql, new { EmployeeId = employeeId });
                List<Enrollment> enrollments = new List<Enrollment>();
                foreach (dynamic data in enrollmentData)
                {
                    Employee? employee = await _employeeRepository.GetByIdAsync((int)data.EmployeeId);
                    Training? training = await _trainingRepository.GetByIdAsync((string)data.TrainingId);
                    if (employee != null && training != null)
                    {
                        enrollments.Add(new Enrollment
                        {
                            Id = data.Id,
                            Employee = employee,
                            Training = training,
                            IsBillable = data.IsBillable
                        });
                    }
                }
                return enrollments;
            }
        }

        public async Task<int> AddAsync(Enrollment enrollment)
        {
            using (IDbConnection connection = _connectionFactory.CreateConnection())
            {
                string sql = "INSERT INTO Enrollments (EmployeeId, TrainingId, IsBillable) VALUES (@EmployeeId, @TrainingId, @IsBillable); SELECT CAST(SCOPE_IDENTITY() as int)";
                return await connection.ExecuteScalarAsync<int>(sql, new { EmployeeId = enrollment.Employee.Id, TrainingId = enrollment.Training.Id, enrollment.IsBillable });
            }
        }

        public async Task UpdateAsync(Enrollment enrollment)
        {
            using (IDbConnection connection = _connectionFactory.CreateConnection())
            {
                string sql = "UPDATE Enrollments SET EmployeeId = @EmployeeId, TrainingId = @TrainingId, IsBillable = @IsBillable WHERE Id = @Id";
                await connection.ExecuteAsync(sql, new { enrollment.Id, EmployeeId = enrollment.Employee.Id, TrainingId = enrollment.Training.Id, enrollment.IsBillable });
            }
        }

        public async Task DeleteAsync(int id)
        {
            using (IDbConnection connection = _connectionFactory.CreateConnection())
            {
                string sql = "DELETE FROM Enrollments WHERE Id = @Id";
                await connection.ExecuteAsync(sql, new { Id = id });
            }
        }
    }
}
