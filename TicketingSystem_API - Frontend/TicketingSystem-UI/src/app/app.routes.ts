import { Routes } from '@angular/router';
import { DashboardComponent } from '../components/dashboard/dashboard.component';
import { LoginComponent } from '../components/login/login.component';
import { TicketListComponent } from '../components/ticket-list/ticket-list.component';
import { TicketCreateComponent } from '../components/ticket-create/ticket-create.component';
import { TicketEditComponent } from '../components/ticket-edit/ticket-edit.component';
import { TicketDetailsComponent } from '../components/ticket-details/ticket-details.component';
import { TicketDeleteComponent } from '../components/ticket-delete/ticket-delete.component';
import { authGuard } from '../guards/auth.guard';

export const routes: Routes = [
    {path: '' , pathMatch: 'full' , redirectTo: 'dashboard'}, // when the URL is localhost:4200 without any thing after it.
    {path: 'login' , component: LoginComponent},

    {path: 'dashboard' , component: DashboardComponent , canActivate: [authGuard]},
    {path: 'tickets' , component: TicketListComponent , canActivate: [authGuard]},
    { path: 'tickets/create', component: TicketCreateComponent , canActivate: [authGuard]},
    { path: 'tickets/edit/:id', component: TicketEditComponent , canActivate: [authGuard]},
    {path: 'tickets/details/:id' , component: TicketDetailsComponent , canActivate: [authGuard]},
    {path: 'tickets/delete/:id' , component: TicketDeleteComponent , canActivate: [authGuard]},

    {path: '**' , pathMatch: 'full', redirectTo: 'login'}
];