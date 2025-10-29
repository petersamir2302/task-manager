import { Link } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext';

export const Navbar = () => {
  const { user, logout } = useAuth();

  return (
    <nav className="bg-white shadow-sm border-b border-gray-200">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="flex justify-between items-center h-16">
          <Link to="/" className="text-2xl font-bold text-blue-600 hover:text-blue-700 transition">
            📋 Task Manager
          </Link>
          
          {user && (
            <div className="flex items-center gap-6">
              <Link 
                to="/projects" 
                className="text-gray-700 hover:text-blue-600 font-medium transition"
              >
                Projects
              </Link>
              <span className="text-gray-600 text-sm">
                {user.firstName} {user.lastName}
              </span>
              <button 
                onClick={logout} 
                className="px-4 py-2 text-gray-600 hover:bg-gray-100 rounded-lg transition"
              >
                Logout
              </button>
            </div>
          )}
        </div>
      </div>
    </nav>
  );
};
