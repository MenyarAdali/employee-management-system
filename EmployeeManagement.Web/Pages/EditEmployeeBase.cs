using EmployeeManagement.Models;
using EmployeeManagement.Web.Services;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeManagement.Web.Pages
{
    public class EditEmployeeBase : ComponentBase
    {
        public Employee Employee { get; set; } = new Employee();

        [Inject]
        public IEmployeeService EmployeeService { get; set; }

        [Inject]
        public IDepartmentService DepartmentService { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        [Parameter]
        public string Id { get; set; }

        public List<Department> Departments { get; set; } = new List<Department>();

        protected async override Task OnInitializedAsync()
        {
            try
            {
                Employee = await EmployeeService.GetEmployee(int.Parse(Id));
                Departments = (await DepartmentService.GetDepartments()).ToList();
                Console.WriteLine($"Nombre de départements chargés: {Departments.Count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors du chargement: {ex.Message}");
            }
        }

        protected async Task HandleValidSubmit()
        {
            try
            {
                Console.WriteLine($"Mise à jour de l'employé: {Employee.FirstName} {Employee.LastName}");
                var result = await EmployeeService.UpdateEmployee(Employee);

                if (result != null)
                {
                    Console.WriteLine("Mise à jour réussie, redirection vers EmployeeList");
                    NavigationManager.NavigateTo("/EmployeeList");
                }
                else
                {
                    Console.WriteLine("Échec de la mise à jour");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur lors de la mise à jour: {ex.Message}");
            }
        }
    }
}