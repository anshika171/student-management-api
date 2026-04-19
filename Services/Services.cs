using System.Collections.Generic;
using StudentApi.Models;
using StudentApi.Repositories;

namespace StudentApi.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;

public StudentService(IStudentRepository repository)
{ 
    _repository = repository;
}

        public List<Student> GetAll()
        {
            return _repository.GetAll();
        }

        public Student? GetById(int id)
        {
            return _repository.GetById(id);
        }

        public void Add(Student student)
        {
             _repository.Add(student);
              
        }
        public void Update(Student student)
        {
            _repository.Update(student);
            
        }

        public void Delete(int id)
        {
            var student = _repository.GetById(id);
            if (student != null)
            {

            _repository.Delete(id);
           
            }

            
        }
    }
}