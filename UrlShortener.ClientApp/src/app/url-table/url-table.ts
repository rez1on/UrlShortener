import { Component, OnInit } from '@angular/core';
import { UrlService } from '../services/url.service';
import { AuthService } from '../services/auth.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-url-table',
  templateUrl: './url-table.html',
  styleUrls: ['./url-table.css'],
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule]
})
export class UrlTableComponent implements OnInit {
  urls: any[] = [];
  newUrl: string = '';
  errorMessage: string = '';

  isLoggedIn: boolean = false;
  isAdmin: boolean = false;
  currentUserId: string | null = null;

  constructor(
    private urlService: UrlService,
    private authService: AuthService
  ) { }

  ngOnInit(): void {
    this.authService.isLoggedIn$.subscribe(loggedIn => {
      this.isLoggedIn = loggedIn;
      this.isAdmin = this.authService.isAdmin();
      this.currentUserId = this.authService.getUserId();
    });
    this.loadUrls();
  }

  loadUrls(): void {
    this.urlService.getAllUrls().subscribe(data => {
      this.urls = data;
    });
  }

  onAddUrl(): void {
    this.errorMessage = '';
    this.urlService.addUrl(this.newUrl).subscribe({
      next: (newUrlEntry) => {
        this.urls.unshift(newUrlEntry);
        this.newUrl = '';
      },
      error: (err) => {
        this.errorMessage = err.error || 'Failed to add URL.';
      }
    });
  }

  onDelete(id: number): void {
    if (!confirm('Are you sure you want to delete this URL?')) return;

    this.urlService.deleteUrl(id).subscribe({
      next: () => {
        this.urls = this.urls.filter(u => u.id !== id);
      },
      error: (err) => {
        alert('Failed to delete URL.');
      }
    });
  }
}
