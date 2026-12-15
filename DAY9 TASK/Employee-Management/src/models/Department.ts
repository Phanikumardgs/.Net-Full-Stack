
export type DepartmentType =
    "IT" | "HR" | "Finance" | "Marketing";

export default class Department {

    public departmentId: number;
    public departmentName: DepartmentType;

    constructor(
        departmentId: number,
        departmentName: DepartmentType
    ) {

        this.departmentId = departmentId;
        this.departmentName = departmentName;
    }

    public displayDepartment(): void {

        console.log("Department ID:", this.departmentId);

        console.log("Department Name:", this.departmentName);
    }
}
