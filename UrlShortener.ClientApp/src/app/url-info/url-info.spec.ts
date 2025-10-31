import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { UrlService } from '../services/url.service';
import { CommonModule } from '@angular/common'; 

@Component({
  selector: 'app-url-info',
  templateUrl: './url-info.html',
  styleUrls: ['./url-info.css'],
  standalone: true, 
  imports: [ 
    CommonModule, 
    RouterModule
  ] 
})
export class UrlInfoComponent implements OnInit {
  urlDetails: any = null;

  constructor(
    private route: ActivatedRoute,
    private urlService: UrlService
  ) { }

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      const id = +idParam; 
      this.urlService.getUrlDetails(id).subscribe(data => {
        this.urlDetails = data;
      });
    }
  }
}