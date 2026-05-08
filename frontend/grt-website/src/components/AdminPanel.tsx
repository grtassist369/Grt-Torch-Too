import React, { useState } from 'react';
import { colors, gradients } from '../theme';
import './AdminPanel.css';

interface AdminStats {
  totalUsers: number;
  activeUsers: number;
  totalTransactions: number;
  totalRevenue: number;
  trustScoreAvg: number;
  systemHealth: number;
}

interface RecentActivity {
  id: string;
  user: string;
  action: string;
  timestamp: Date;
  status: 'success' | 'pending' | 'error';
}

const AdminPanel: React.FC = () => {
  const [activeTab, setActiveTab] = useState('overview');
  const [stats] = useState<AdminStats>({
    totalUsers: 12543,
    activeUsers: 3421,
    totalTransactions: 54829,
    totalRevenue: 2543210,
    trustScoreAvg: 78.5,
    systemHealth: 99.9,
  });

  const [recentActivity] = useState<RecentActivity[]>([
    {
      id: '1',
      user: 'John Doe',
      action: 'Created new business account',
      timestamp: new Date(Date.now() - 5 * 60000),
      status: 'success',
    },
    {
      id: '2',
      user: 'Jane Smith',
      action: 'Updated trust profile',
      timestamp: new Date(Date.now() - 15 * 60000),
      status: 'success',
    },
    {
      id: '3',
      user: 'Mike Johnson',
      action: 'Listed marketplace item',
      timestamp: new Date(Date.now() - 30 * 60000),
      status: 'success',
    },
    {
      id: '4',
      user: 'Sarah Williams',
      action: 'Failed login attempt',
      timestamp: new Date(Date.now() - 45 * 60000),
      status: 'error',
    },
    {
      id: '5',
      user: 'Tom Brown',
      action: 'Initiated transaction',
      timestamp: new Date(Date.now() - 60 * 60000),
      status: 'pending',
    },
  ]);

  const tabs = [
    { id: 'overview', label: 'Overview', icon: '📊' },
    { id: 'users', label: 'Users', icon: '👥' },
    { id: 'transactions', label: 'Transactions', icon: '💼' },
    { id: 'security', label: 'Security', icon: '🔒' },
    { id: 'settings', label: 'Settings', icon: '⚙️' },
  ];

  return (
    <div className="admin-panel">
      {/* Header */}
      <header className="admin-header glass-card">
        <div className="header-left">
          <h1>Admin Dashboard</h1>
          <p>Manage and monitor the GRT Torch Bearer platform</p>
        </div>

        <div className="header-right">
          <div className="search-box">
            <input type="text" placeholder="Search..." />
          </div>
          <button className="btn-icon">🔔</button>
          <button className="btn-icon">⚙️</button>
          <div className="admin-avatar">👨‍💼</div>
        </div>
      </header>

      <div className="admin-content">
        {/* Sidebar Navigation */}
        <aside className="admin-sidebar">
          <div className="sidebar-logo">
            <span className="logo-icon">🔥</span>
            <span className="logo-text">GRT Admin</span>
          </div>

          <nav className="admin-nav">
            {tabs.map((tab) => (
              <button
                key={tab.id}
                className={`nav-item ${activeTab === tab.id ? 'active' : ''}`}
                onClick={() => setActiveTab(tab.id)}
                style={{
                  background:
                    activeTab === tab.id
                      ? gradients.activeSlide
                      : 'transparent',
                  color:
                    activeTab === tab.id
                      ? 'white'
                      : colors.text.muted,
                  boxShadow:
                    activeTab === tab.id
                      ? `0 0 20px ${colors.glow.blue}`
                      : 'none',
                }}
              >
                <span>{tab.icon}</span>
                <span>{tab.label}</span>
              </button>
            ))}
          </nav>

          <div className="sidebar-footer">
            <button className="btn btn-secondary" style={{ width: '100%' }}>
              📞 Support
            </button>
          </div>
        </aside>

        {/* Main Content */}
        <main className="admin-main">
          {activeTab === 'overview' && (
            <div className="overview-content">
              {/* Stats Grid */}
              <section className="stats-section">
                <h2>Platform Statistics</h2>

                <div className="stats-grid">
                  <div className="stat-card glass-card">
                    <div className="stat-header">
                      <h3>Total Users</h3>
                      <span className="stat-icon">👥</span>
                    </div>
                    <div className="stat-value">
                      {stats.totalUsers.toLocaleString()}
                    </div>
                    <div className="stat-change positive">
                      +12.5% from last month
                    </div>
                  </div>

                  <div className="stat-card glass-card">
                    <div className="stat-header">
                      <h3>Active Users</h3>
                      <span className="stat-icon">🟢</span>
                    </div>
                    <div className="stat-value">
                      {stats.activeUsers.toLocaleString()}
                    </div>
                    <div className="stat-change positive">
                      +8.3% today
                    </div>
                  </div>

                  <div className="stat-card glass-card">
                    <div className="stat-header">
                      <h3>Total Transactions</h3>
                      <span className="stat-icon">💳</span>
                    </div>
                    <div className="stat-value">
                      {stats.totalTransactions.toLocaleString()}
                    </div>
                    <div className="stat-change positive">
                      +23.1% from last month
                    </div>
                  </div>

                  <div className="stat-card glass-card">
                    <div className="stat-header">
                      <h3>Revenue</h3>
                      <span className="stat-icon">💰</span>
                    </div>
                    <div className="stat-value">
                      ${(stats.totalRevenue / 1000000).toFixed(2)}M
                    </div>
                    <div className="stat-change positive">
                      +15.7% from last quarter
                    </div>
                  </div>

                  <div className="stat-card glass-card">
                    <div className="stat-header">
                      <h3>Avg Trust Score</h3>
                      <span className="stat-icon">🛡️</span>
                    </div>
                    <div className="stat-value">{stats.trustScoreAvg}</div>
                    <div className="stat-change positive">
                      Healthy ecosystem
                    </div>
                  </div>

                  <div className="stat-card glass-card">
                    <div className="stat-header">
                      <h3>System Health</h3>
                      <span className="stat-icon">⚡</span>
                    </div>
                    <div className="stat-value">
                      {stats.systemHealth}%
                    </div>
                    <div className="stat-change positive">
                      All systems operational
                    </div>
                  </div>
                </div>
              </section>

              {/* Charts Section */}
              <section className="charts-section">
                <div className="chart-container glass-card">
                  <h3>User Growth Trend</h3>
                  <div className="chart-placeholder">
                    <p>📈 Chart visualization will be here</p>
                    <div className="mini-chart"></div>
                  </div>
                </div>

                <div className="chart-container glass-card">
                  <h3>Transaction Distribution</h3>
                  <div className="chart-placeholder">
                    <p>📊 Pie chart will be here</p>
                    <div className="pie-chart"></div>
                  </div>
                </div>
              </section>

              {/* Recent Activity */}
              <section className="activity-section">
                <h2>Recent Activity</h2>

                <div className="activity-table glass-card">
                  <table>
                    <thead>
                      <tr>
                        <th>User</th>
                        <th>Action</th>
                        <th>Status</th>
                        <th>Time</th>
                      </tr>
                    </thead>
                    <tbody>
                      {recentActivity.map((activity) => (
                        <tr key={activity.id}>
                          <td>
                            <span className="activity-user">
                              👤 {activity.user}
                            </span>
                          </td>
                          <td>{activity.action}</td>
                          <td>
                            <span
                              className={`status-badge ${activity.status}`}
                            >
                              {activity.status.toUpperCase()}
                            </span>
                          </td>
                          <td className="time">
                            {activity.timestamp.toLocaleTimeString()}
                          </td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              </section>
            </div>
          )}

          {activeTab === 'users' && (
            <div className="users-content">
              <h2>User Management</h2>

              <div className="users-toolbar">
                <input
                  type="text"
                  placeholder="Search users..."
                  className="toolbar-input"
                />
                <select className="toolbar-select">
                  <option>All Users</option>
                  <option>Active</option>
                  <option>Inactive</option>
                  <option>Suspended</option>
                </select>
                <button className="btn btn-primary">⬇️ Export</button>
              </div>

              <div className="users-grid glass-card">
                <table>
                  <thead>
                    <tr>
                      <th>User ID</th>
                      <th>Name</th>
                      <th>Email</th>
                      <th>Status</th>
                      <th>Trust Score</th>
                      <th>Joined</th>
                      <th>Actions</th>
                    </tr>
                  </thead>
                  <tbody>
                    {[1, 2, 3, 4, 5].map((i) => (
                      <tr key={i}>
                        <td>#USR{String(i).padStart(5, '0')}</td>
                        <td>User {i}</td>
                        <td>user{i}@grt.com</td>
                        <td>
                          <span className="status-badge success">
                            ACTIVE
                          </span>
                        </td>
                        <td>
                          <span className="score">{85 - i * 2}</span>
                        </td>
                        <td>2024-01-{String(i).padStart(2, '0')}</td>
                        <td>
                          <button className="btn-action">✏️</button>
                          <button className="btn-action">👁️</button>
                          <button className="btn-action">🗑️</button>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
          )}

          {activeTab === 'security' && (
            <div className="security-content">
              <h2>Security & Compliance</h2>

              <div className="security-grid">
                <div className="security-card glass-card">
                  <h3>🔒 Data Encryption</h3>
                  <p>All data is encrypted with AES-256</p>
                  <div className="security-status success">Status: ✓ Active</div>
                </div>

                <div className="security-card glass-card">
                  <h3>🛡️ DDoS Protection</h3>
                  <p>Advanced DDoS mitigation enabled</p>
                  <div className="security-status success">Status: ✓ Active</div>
                </div>

                <div className="security-card glass-card">
                  <h3>📝 Audit Logs</h3>
                  <p>All actions are logged and monitored</p>
                  <button className="btn btn-secondary">View Logs</button>
                </div>

                <div className="security-card glass-card">
                  <h3>🔑 Backup Systems</h3>
                  <p>Automated daily backups with 30-day retention</p>
                  <button className="btn btn-secondary">Run Backup</button>
                </div>

                <div className="security-card glass-card">
                  <h3>📱 2FA Status</h3>
                  <p>Two-factor authentication: {stats.activeUsers} users enabled</p>
                  <button className="btn btn-secondary">Configure</button>
                </div>

                <div className="security-card glass-card">
                  <h3>🚨 Alert System</h3>
                  <p>Real-time security alerts and notifications</p>
                  <div className="security-status success">Status: ✓ Active</div>
                </div>
              </div>
            </div>
          )}

          {activeTab === 'settings' && (
            <div className="settings-content">
              <h2>System Settings</h2>

              <div className="settings-sections">
                <div className="settings-section glass-card">
                  <h3>General Settings</h3>

                  <div className="setting-item">
                    <label>Platform Name</label>
                    <input type="text" defaultValue="GRT Torch Bearer" />
                  </div>

                  <div className="setting-item">
                    <label>Support Email</label>
                    <input
                      type="email"
                      defaultValue="support@grt.com"
                    />
                  </div>

                  <div className="setting-item">
                    <label>Maintenance Mode</label>
                    <label className="toggle">
                      <input type="checkbox" />
                      <span className="toggle-slider"></span>
                    </label>
                  </div>

                  <button className="btn btn-primary">Save Changes</button>
                </div>

                <div className="settings-section glass-card">
                  <h3>API Settings</h3>

                  <div className="setting-item">
                    <label>API Rate Limit (requests/min)</label>
                    <input type="number" defaultValue="1000" />
                  </div>

                  <div className="setting-item">
                    <label>API Timeout (seconds)</label>
                    <input type="number" defaultValue="30" />
                  </div>

                  <div className="setting-item">
                    <label>Enable API Logging</label>
                    <label className="toggle">
                      <input type="checkbox" defaultChecked />
                      <span className="toggle-slider"></span>
                    </label>
                  </div>

                  <button className="btn btn-primary">Save Changes</button>
                </div>

                <div className="settings-section glass-card">
                  <h3>Email Configuration</h3>

                  <div className="setting-item">
                    <label>SMTP Server</label>
                    <input
                      type="text"
                      defaultValue="smtp.grt.com"
                    />
                  </div>

                  <div className="setting-item">
                    <label>SMTP Port</label>
                    <input type="number" defaultValue="587" />
                  </div>

                  <div className="setting-item">
                    <label>Enable Email Notifications</label>
                    <label className="toggle">
                      <input type="checkbox" defaultChecked />
                      <span className="toggle-slider"></span>
                    </label>
                  </div>

                  <button className="btn btn-primary">Save Changes</button>
                </div>
              </div>
            </div>
          )}

          {activeTab === 'transactions' && (
            <div className="transactions-content">
              <h2>Transaction Management</h2>

              <div className="transactions-toolbar">
                <input
                  type="text"
                  placeholder="Search transactions..."
                  className="toolbar-input"
                />
                <input type="date" className="toolbar-input" />
                <select className="toolbar-select">
                  <option>All Status</option>
                  <option>Completed</option>
                  <option>Pending</option>
                  <option>Failed</option>
                </select>
              </div>

              <div className="transactions-table glass-card">
                <table>
                  <thead>
                    <tr>
                      <th>Transaction ID</th>
                      <th>From</th>
                      <th>To</th>
                      <th>Amount</th>
                      <th>Status</th>
                      <th>Date</th>
                      <th>Actions</th>
                    </tr>
                  </thead>
                  <tbody>
                    {[1, 2, 3, 4, 5].map((i) => (
                      <tr key={i}>
                        <td>#TXN{String(i * 10000).padStart(6, '0')}</td>
                        <td>User {i}</td>
                        <td>User {i + 1}</td>
                        <td>${(Math.random() * 10000).toFixed(2)}</td>
                        <td>
                          <span className="status-badge success">
                            COMPLETED
                          </span>
                        </td>
                        <td>2024-05-{String(i).padStart(2, '0')}</td>
                        <td>
                          <button className="btn-action">👁️</button>
                          <button className="btn-action">📋</button>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
          )}
        </main>
      </div>
    </div>
  );
};

export default AdminPanel;
