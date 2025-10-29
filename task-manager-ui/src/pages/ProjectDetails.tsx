import { useState, useEffect } from 'react';
import { useParams, Link } from 'react-router-dom';
import { projectsAPI, tasksAPI } from '../services/api';
import type { ProjectDetails as ProjectDetailsType, Task, TaskStatus, TaskPriority } from '../types';

const statusConfig = [
  { label: '📝 Todo', color: 'border-gray-400' },
  { label: '🔄 In Progress', color: 'border-blue-500' },
  { label: '👀 In Review', color: 'border-yellow-500' },
  { label: '✅ Done', color: 'border-green-500' },
];

const priorityConfig = [
  { label: 'Low', bg: 'bg-gray-500' },
  { label: 'Medium', bg: 'bg-blue-500' },
  { label: 'High', bg: 'bg-yellow-500' },
  { label: 'Critical', bg: 'bg-red-500' },
];

export const ProjectDetails = () => {
  const { id } = useParams<{ id: string }>();
  const [project, setProject] = useState<ProjectDetailsType | null>(null);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [newTask, setNewTask] = useState({
    title: '',
    description: '',
    priority: 1 as TaskPriority,
  });

  useEffect(() => {
    loadProject();
  }, [id]);

  const loadProject = async () => {
    if (!id) return;
    try {
      const response = await projectsAPI.getById(parseInt(id));
      setProject(response.data);
    } catch (error) {
      console.error('Failed to load project:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleCreateTask = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!id) return;

    try {
      await tasksAPI.create(parseInt(id), newTask);
      setNewTask({ title: '', description: '', priority: 1 });
      setShowModal(false);
      loadProject();
    } catch (error) {
      console.error('Failed to create task:', error);
    }
  };

  const handleStatusChange = async (task: Task, newStatus: TaskStatus) => {
    try {
      await tasksAPI.update(task.projectId, task.id, { status: newStatus });
      loadProject();
    } catch (error) {
      console.error('Failed to update task:', error);
    }
  };

  const handleDeleteTask = async (taskId: number) => {
    if (!id || !confirm('Delete this task?')) return;

    try {
      await tasksAPI.delete(parseInt(id), taskId);
      loadProject();
    } catch (error) {
      console.error('Failed to delete task:', error);
    }
  };

  if (loading) {
    return (
      <div className="flex items-center justify-center min-h-[60vh]">
        <div className="text-gray-500 text-lg">Loading project...</div>
      </div>
    );
  }

  if (!project) {
    return <div className="max-w-7xl mx-auto px-4 py-8">Project not found</div>;
  }

  const tasksByStatus = {
    0: project.tasks.filter(t => t.status === 0),
    1: project.tasks.filter(t => t.status === 1),
    2: project.tasks.filter(t => t.status === 2),
    3: project.tasks.filter(t => t.status === 3),
  };

  return (
    <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-4 mb-8">
        <div>
          <Link 
            to="/projects" 
            className="text-blue-600 hover:text-blue-700 text-sm font-medium mb-2 inline-block"
          >
            ← Back to Projects
          </Link>
          <h1 className="text-3xl font-bold text-gray-900">{project.name}</h1>
          {project.description && (
            <p className="text-gray-600 mt-1">{project.description}</p>
          )}
        </div>
        <button 
          onClick={() => setShowModal(true)} 
          className="bg-blue-600 text-white px-6 py-3 rounded-lg font-medium hover:bg-blue-700 transition whitespace-nowrap"
        >
          + New Task
        </button>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
        {[0, 1, 2, 3].map((status) => (
          <div key={status} className="bg-gray-100 rounded-xl p-4 min-h-[500px]">
            <div className={`flex justify-between items-center mb-4 pb-3 border-b-4 ${statusConfig[status].color}`}>
              <h3 className="font-semibold text-gray-800">
                {statusConfig[status].label}
              </h3>
              <span className="bg-white text-gray-600 px-3 py-1 rounded-full text-xs font-semibold">
                {tasksByStatus[status as TaskStatus].length}
              </span>
            </div>
            
            <div className="space-y-3">
              {tasksByStatus[status as TaskStatus].map((task) => (
                <div 
                  key={task.id} 
                  className="bg-white p-4 rounded-lg shadow-sm hover:shadow-md transition-shadow"
                >
                  <div className="flex justify-between items-start mb-2">
                    <h4 className="font-medium text-gray-900 text-sm flex-1 leading-snug">
                      {task.title}
                    </h4>
                    <button 
                      onClick={() => handleDeleteTask(task.id)}
                      className="text-gray-400 hover:text-red-500 text-lg transition ml-2"
                      title="Delete task"
                    >
                      ×
                    </button>
                  </div>
                  
                  {task.description && (
                    <p className="text-gray-600 text-xs mb-3 leading-relaxed">
                      {task.description}
                    </p>
                  )}
                  
                  <div className="mb-3">
                    <span 
                      className={`inline-block px-2 py-1 rounded text-white text-xs font-semibold ${priorityConfig[task.priority].bg}`}
                    >
                      {priorityConfig[task.priority].label}
                    </span>
                  </div>

                  <div className="flex gap-2 pt-3 border-t border-gray-200">
                    {task.status > 0 && (
                      <button 
                        onClick={() => handleStatusChange(task, (task.status - 1) as TaskStatus)}
                        className="flex-1 text-xs py-2 bg-gray-100 text-gray-700 rounded hover:bg-gray-200 transition font-medium"
                      >
                        ← Back
                      </button>
                    )}
                    {task.status < 3 && (
                      <button 
                        onClick={() => handleStatusChange(task, (task.status + 1) as TaskStatus)}
                        className="flex-1 text-xs py-2 bg-blue-100 text-blue-700 rounded hover:bg-blue-200 transition font-medium"
                      >
                        Forward →
                      </button>
                    )}
                  </div>
                </div>
              ))}
              
              {tasksByStatus[status as TaskStatus].length === 0 && (
                <div className="text-center text-gray-400 py-8 text-sm">
                  No tasks
                </div>
              )}
            </div>
          </div>
        ))}
      </div>

      {showModal && (
        <div 
          className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50 p-4"
          onClick={() => setShowModal(false)}
        >
          <div 
            className="bg-white rounded-2xl p-8 max-w-md w-full"
            onClick={(e) => e.stopPropagation()}
          >
            <h2 className="text-2xl font-bold mb-6 text-gray-900">Create New Task</h2>
            
            <form onSubmit={handleCreateTask} className="space-y-5">
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-2">
                  Task Title
                </label>
                <input
                  type="text"
                  value={newTask.title}
                  onChange={(e) => setNewTask({ ...newTask, title: e.target.value })}
                  required
                  placeholder="Design homepage mockup"
                  className="w-full px-4 py-3 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent transition"
                />
              </div>
              
              <div>
                <label className="block text-sm font-medium text-gray-700 mb-2">
                  Description (optional)
                </label>
                <textarea
                  value={newTask.description}
                  onChange={(e) => setNewTask({ ...newTask, description: e.target.value })}
                  placeholder="Task description..."
                  rows={3}
                  className="w-full px-4 py-3 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent transition resize-none"
                />
              </div>

              <div>
                <label className="block text-sm font-medium text-gray-700 mb-2">
                  Priority
                </label>
                <select 
                  value={newTask.priority}
                  onChange={(e) => setNewTask({ ...newTask, priority: parseInt(e.target.value) as TaskPriority })}
                  className="w-full px-4 py-3 border border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 focus:border-transparent transition"
                >
                  <option value="0">Low</option>
                  <option value="1">Medium</option>
                  <option value="2">High</option>
                  <option value="3">Critical</option>
                </select>
              </div>

              <div className="flex gap-3 pt-2">
                <button 
                  type="button" 
                  onClick={() => setShowModal(false)} 
                  className="flex-1 px-6 py-3 border border-gray-300 text-gray-700 rounded-lg font-medium hover:bg-gray-50 transition"
                >
                  Cancel
                </button>
                <button 
                  type="submit" 
                  className="flex-1 px-6 py-3 bg-blue-600 text-white rounded-lg font-medium hover:bg-blue-700 transition"
                >
                  Create Task
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
};
