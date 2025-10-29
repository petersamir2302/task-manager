# Task Management UI

Modern React frontend for the Task Management API built with TypeScript, Vite, React Router, and **Tailwind CSS**.

## Features

✅ User authentication (Login/Register)  
✅ Project management  
✅ Kanban board for task tracking  
✅ Drag-and-drop workflow (Todo → In Progress → In Review → Done)  
✅ Real-time updates  
✅ Responsive design  
✅ Modern UI with **Tailwind CSS**  
✅ Smooth animations and transitions  

## Tech Stack

- **React 18** with TypeScript
- **Vite** - Fast build tool
- **React Router** - Client-side routing
- **Axios** - HTTP client
- **Context API** - State management
- **Tailwind CSS** - Utility-first CSS framework

## Prerequisites

- Node.js 18+ installed
- Backend API running on `http://localhost:5199`

## Setup

### 1. Install Dependencies
```bash
npm install
```

### 2. Start Development Server
```bash
npm run dev
```

The app will open at `http://localhost:3000`

## Project Structure

```
src/
├── components/       # Reusable components
│   ├── Navbar.tsx    # Navigation with Tailwind
│   └── PrivateRoute.tsx
├── contexts/         # React Context providers
│   └── AuthContext.tsx
├── pages/            # Page components with Tailwind
│   ├── Login.tsx
│   ├── Register.tsx
│   ├── Projects.tsx
│   └── ProjectDetails.tsx (Kanban board)
├── services/         # API integration
│   └── api.ts
├── types/            # TypeScript interfaces
│   └── index.ts
├── App.tsx           # Main app component
├── index.css         # Tailwind directives
└── main.tsx          # Entry point
```

## Tailwind CSS

This project uses Tailwind CSS for styling. Benefits:

- **Utility-first**: Fast development with utility classes
- **Responsive**: Built-in responsive design
- **Customizable**: Easy to extend and customize
- **Modern**: Industry-standard CSS framework
- **No CSS files**: Styling directly in components

### Example Component with Tailwind:
```tsx
<button className="bg-blue-600 text-white px-6 py-3 rounded-lg hover:bg-blue-700 transition">
  Click Me
</button>
```

## Features Guide

### Authentication
- Register with email, password, first name, and last name
- Login with email and password
- JWT token stored in localStorage
- Auto-redirect to projects after login

### Projects
- Create new projects
- View all your projects in a responsive grid
- See task count for each project
- Delete projects with confirmation

### Task Management (Kanban Board)
- **4 Columns**: Todo, In Progress, In Review, Done
- **Create Tasks**: With title, description, and priority
- **Move Tasks**: Between columns with forward/backward buttons
- **Delete Tasks**: Remove completed or unnecessary tasks
- **Priority Levels**: Low (gray), Medium (blue), High (yellow), Critical (red)
- **Fully Responsive**: Works on mobile, tablet, and desktop

## API Integration

The app connects to the backend API at `http://localhost:5199/api`.

Endpoints used:
- `POST /auth/register` - User registration
- `POST /auth/login` - User login
- `GET /auth/me` - Get current user
- `GET /projects` - List projects
- `GET /projects/:id` - Get project details
- `POST /projects` - Create project
- `DELETE /projects/:id` - Delete project
- `GET /projects/:id/tasks` - List tasks
- `POST /projects/:id/tasks` - Create task
- `PUT /projects/:id/tasks/:id` - Update task
- `DELETE /projects/:id/tasks/:id` - Delete task

## Development

### Run Dev Server
```bash
npm run dev
```

### Build for Production
```bash
npm run build
```

### Preview Production Build
```bash
npm run preview
```

## Tailwind Configuration

Tailwind is configured in `tailwind.config.js`:
```js
export default {
  content: [
    "./index.html",
    "./src/**/*.{js,ts,jsx,tsx}",
  ],
  theme: {
    extend: {},
  },
  plugins: [],
}
```

## Styling Philosophy

- **Utility-first**: Use Tailwind utility classes directly in components
- **Responsive**: Mobile-first responsive design
- **Consistent**: Tailwind's design system ensures consistency
- **Fast**: No need to write custom CSS files

### Color Palette:
- **Primary**: Blue (`blue-600`, `blue-700`)
- **Success**: Green (`green-500`)
- **Warning**: Yellow (`yellow-500`)
- **Danger**: Red (`red-500`)
- **Neutral**: Gray shades (`gray-100` to `gray-900`)

## Full-Stack Demo

1. **Start Backend**: `cd integrant-backend-demo && dotnet run`
2. **Start Frontend**: `cd task-management-ui && npm run dev`
3. **Open Browser**: Navigate to `http://localhost:3000`
4. **Register**: Create a new account
5. **Create Project**: Add your first project
6. **Add Tasks**: Create tasks and move them through the workflow

## Responsive Design

The app is fully responsive:
- **Mobile**: Single column layout, stacked kanban columns
- **Tablet**: 2-column layout for kanban board
- **Desktop**: Full 4-column kanban board, 3-column project grid

## Future Enhancements

- Drag and drop for tasks (with @dnd-kit)
- Task filtering and search
- Due date calendar integration
- Task assignment to multiple users
- Project sharing and collaboration
- Activity timeline
- Dark mode (easy with Tailwind)
- Custom themes

## Tailwind vs Custom CSS

**Why Tailwind?**
- ✅ Faster development
- ✅ Consistent design system
- ✅ No CSS file management
- ✅ Smaller bundle size (unused CSS purged)
- ✅ Industry standard
- ✅ Great for team collaboration

**Example Comparison:**

Custom CSS:
```css
/* styles.css */
.button-primary {
  background-color: #3B82F6;
  color: white;
  padding: 0.75rem 1.5rem;
  border-radius: 0.5rem;
}
```

Tailwind:
```tsx
<button className="bg-blue-600 text-white px-6 py-3 rounded-lg">
  Button
</button>
```

## License

MIT - Built as a full-stack demo project with modern frontend practices.
