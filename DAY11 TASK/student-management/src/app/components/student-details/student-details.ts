import { Component } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';

@Component({
  selector: 'app-student-details',
  imports: [RouterLink],
  templateUrl: './student-details.html',
  styleUrl: './student-details.css'
})
export class StudentDetails {

  student: any;

  students = [

    {
      rollNo: 101,
      name: 'Rahul Kumar',
      department: 'CSE',
      email: 'rahul@example.com',
      image: 'https://i.pravatar.cc/150?img=1'
    },

    {
      rollNo: 102,
      name: 'Priya Sharma',
      department: 'ECE',
      email: 'priya@example.com',
      image: 'https://i.pravatar.cc/150?img=2'
    },

    {
      rollNo: 103,
      name: 'Arjun Reddy',
      department: 'IT',
      email: 'arjun@example.com',
      image: 'https://i.pravatar.cc/150?img=3'
    },

    {
      rollNo: 104,
      name: 'Sneha Rao',
      department: 'CSE',
      email: 'sneha@example.com',
      image: 'https://i.pravatar.cc/150?img=4'
    },

    {
      rollNo: 105,
      name: 'Kiran Kumar',
      department: 'ECE',
      email: 'kiran@example.com',
      image: 'https://i.pravatar.cc/150?img=5'
    },

    {
      rollNo: 106,
      name: 'Anjali Singh',
      department: 'IT',
      email: 'anjali@example.com',
      image: 'https://i.pravatar.cc/150?img=6'
    }

  ];

  constructor(private route: ActivatedRoute) {

    this.route.params.subscribe(params => {

      const id = Number(params['id']);

      this.student = this.students.find(
        student => student.rollNo === id
      );

    });

  }

}
