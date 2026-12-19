import { Component } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { StudentCard } from '../student-card/student-card';

@Component({
  selector: 'app-students',
  imports: [StudentCard, RouterLink],
  templateUrl: './students.html',
  styleUrl: './students.css'
})
export class Students {

  allStudents = [

    {
      rollNo: 101,
      name: 'Rahul Kumar',
      department: 'CSE',
      image: 'https://i.pravatar.cc/150?img=1'
    },

    {
      rollNo: 102,
      name: 'Priya Sharma',
      department: 'ECE',
      image: 'https://i.pravatar.cc/150?img=2'
    },

    {
      rollNo: 103,
      name: 'Arjun Reddy',
      department: 'IT',
      image: 'https://i.pravatar.cc/150?img=3'
    },

    {
      rollNo: 104,
      name: 'Sneha Rao',
      department: 'CSE',
      image: 'https://i.pravatar.cc/150?img=4'
    },

    {
      rollNo: 105,
      name: 'Kiran Kumar',
      department: 'ECE',
      image: 'https://i.pravatar.cc/150?img=5'
    },

    {
      rollNo: 106,
      name: 'Anjali Singh',
      department: 'IT',
      image: 'https://i.pravatar.cc/150?img=6'
    }

  ];

  students = this.allStudents;

  constructor(private route: ActivatedRoute) {

    this.route.queryParams.subscribe(params => {

      const department = params['department'];

      if (department) {

        this.students = this.allStudents.filter(
          student => student.department === department
        );

      } else {

        this.students = this.allStudents;

      }

    });

  }

}
