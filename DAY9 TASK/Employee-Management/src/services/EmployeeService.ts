
import Employee from "../models/Employee";
import { LogMethod } from "../decorators/LogMethod";

export class EmployeeService {

    private employees: Employee[] = [];

    // Add Employee
    @LogMethod
    public addEmployee(employee: Employee): void {

        const existing = this.employees.find(
            emp => emp.id === employee.id
        );

        if (existing) {
            console.log("Employee ID already exists!");
            return;
        }

        this.employees.push(employee);

        console.log("Employee Added Successfully!");
    }

    // Display Employees
    public displayEmployees(): void {

        console.log("\n===== EMPLOYEE LIST =====");

        if (this.employees.length === 0) {
            console.log("No employees found!");
            return;
        }

        this.employees.forEach(employee => {
            console.log(employee.displayDetails());
        });
    }

    // Update Salary
    @LogMethod
    public updateSalary(
        employeeId: number,
        newSalary: number
    ): void {

        const employee = this.employees.find(
            emp => emp.id === employeeId
        );

        if (employee) {

            employee.salary = newSalary;

            console.log(
                `Salary updated successfully for ${employee.name}`
            );

        } else {

            console.log("Employee not found!");
        }
    }

    // Search Employee
    public searchEmployee(
        employeeId: number
    ): Employee | undefined {

        return this.employees.find(
            emp => emp.id === employeeId
        );
    }

    // Delete Employee
    public deleteEmployee(employeeId: number): void {

        const index = this.employees.findIndex(
            emp => emp.id === employeeId
        );

        if (index !== -1) {

            this.employees.splice(index, 1);

            console.log("Employee deleted successfully!");

        } else {

            console.log("Employee not found!");
        }
    }
}
