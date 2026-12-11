using Core.DTOs;
using Core.Models;
using DataAccess.Interfaces;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Infrastructure.Services
{
    public class PersonService : IPersonService
    {
        private readonly IGenericRepository<Person> _personRepository;
        private readonly ILogger<PersonService> _logger;

        public PersonService(
            IGenericRepository<Person> personRepository,
            ILogger<PersonService> logger)
        {
            _personRepository = personRepository;
            _logger = logger;
        }

        public List<PersonResponseDto> GetAllPeople()
        {
            return _personRepository.GetAll().Select(ToResponseDto).ToList();
        }

        public PersonResponseDto? GetPersonById(int id)
        {
            Person? person = _personRepository.GetById(id);
            return person == null ? null : ToResponseDto(person);
        }

        public PersonResponseDto AddPerson(PersonCreateDto personDto)
        {
            Person person = new Person
            {
                NationalNo = personDto.NationalNo,
                FirstName = personDto.FirstName,
                LastName = personDto.LastName,
                DateOfBirth = personDto.DateOfBirth,
                Gender = personDto.Gender,
                Phone = personDto.Phone,
                Email = personDto.Email,
                Address = personDto.Address
            };

            _personRepository.Add(person);
            _logger.LogInformation("Created person {PersonId}", person.PersonId);
            return ToResponseDto(person);
        }

        public PersonResponseDto? UpdatePerson(int id, PersonCreateDto personDto)
        {
            Person? person = _personRepository.GetById(id);

            if (person == null)
            {
                return null;
            }

            person.NationalNo = personDto.NationalNo;
            person.FirstName = personDto.FirstName;
            person.LastName = personDto.LastName;
            person.DateOfBirth = personDto.DateOfBirth;
            person.Gender = personDto.Gender;
            person.Phone = personDto.Phone;
            person.Email = personDto.Email;
            person.Address = personDto.Address;

            _personRepository.Update(person);
            _logger.LogInformation("Updated person {PersonId}", id);
            return ToResponseDto(person);
        }

        public int DeletePerson(int id)
        {
            Person? person = _personRepository.GetById(id);

            if (person == null)
            {
                return 0;
            }

            int deletedRows = _personRepository.Delete(person);
            _logger.LogInformation("Deleted person {PersonId}", id);
            return deletedRows;
        }

        public PaginatedPersonResponseDto SearchPeople(
            string? search,
            string? gender,
            int page,
            int pageSize,
            bool descending)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? 10 : pageSize;

            List<Person> people = _personRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(search))
            {
                people = people
                    .Where(person =>
                        person.NationalNo.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        person.FirstName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        person.LastName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        person.Email.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(gender))
            {
                people = people
                    .Where(person => string.Equals(
                        person.Gender,
                        gender,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            people = descending
                ? people.OrderByDescending(person => person.LastName).ToList()
                : people.OrderBy(person => person.LastName).ToList();

            int totalCount = people.Count;

            return new PaginatedPersonResponseDto
            {
                People = people
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(ToResponseDto)
                    .ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        private PersonResponseDto ToResponseDto(Person person)
        {
            return new PersonResponseDto
            {
                PersonId = person.PersonId,
                NationalNo = person.NationalNo,
                FirstName = person.FirstName,
                LastName = person.LastName,
                DateOfBirth = person.DateOfBirth,
                Gender = person.Gender,
                Phone = person.Phone,
                Email = person.Email,
                Address = person.Address
            };
        }
    }
}
