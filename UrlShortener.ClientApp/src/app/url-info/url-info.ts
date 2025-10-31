import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, RouterModule } from '@angular/router'; // <-- ДОДАНО RouterModule
import { UrlService } from '../services/url.service';

// --- ДОДАНО ---
import { CommonModule } from '@angular/common'; // Для *ngIf, date
// ---

@Component({
  selector: 'app-url-info',
  templateUrl: './url-info.html',
  styleUrls: ['./url-info.css'],
  standalone: true, 
  imports: [ 
    CommonModule, 
    RouterModule // <-- ДОДАНО
  ] 
})
export class UrlInfoComponent implements OnInit {
  urlDetails: any = null;

  constructor(
    private route: ActivatedRoute,
    private urlService: UrlService
  ) { }

  // --- ОСЬ ТУТ БУЛО ВИПРАВЛЕНО ---
  ngOnInit(): void { // <-- Я прибрав зайве ": void"
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      const id = +idParam; // Конвертуємо в число
      this.urlService.getUrlDetails(id).subscribe(data => {
        this.urlDetails = data;
      });
    }
  }
}