import React, { useState } from 'react';
import { colors, gradients } from '../theme';
import './Settings.css';

const Settings: React.FC = () => {
  const [activeTab, setActiveTab] = useState('account');
  const [settings, setSettings] = useState({
    profileName: 'John Doe',
    email: 'john.doe@grt.com',
    phone: '+1 (555) 123-4567',
    bio: 'Professional network enthusiast',
    language: 'English',
    timezone: 'Eastern Time',
    theme: 'dark',
    notifications: {
      emailNotifications: true,
      pushNotifications: true,
      marketingEmails: false,
      securityAlerts: true,
    },
    privacy: {
      profileVisibility: 'public',
      showTrustScore: true,
      showActivity: false,
      allowMessages: true,
    },
  });

  const tabs = [
    { id: 'account', label: 'Account', icon: '👤' },
    { id: 'security', label: 'Security', icon: '🔒' },
    { id: 'notifications', label: 'Notifications', icon: '🔔' },
    { id: 'privacy', label: 'Privacy', icon: '👁️' },
    { id: 'preferences', label: 'Preferences', icon: '⚙️' },
  ];

  const handleSettingChange = (key: string, value: any) => {
    setSettings((prev) => ({
      ...prev,
      [key]: value,
    }));
  };

  const handleNotificationChange = (key: string, value: boolean) => {
    setSettings((prev) => ({
      ...prev,
      notifications: {
        ...prev.notifications,
        [key]: value,
      },
    }));
  };

  const handlePrivacyChange = (key: string, value: any) => {
    setSettings((prev) => ({
      ...prev,
      privacy: {
        ...prev.privacy,
        [key]: value,
      },
    }));
  };

  return (
    <div className="settings-page">
      {/* Header */}
      <header className="settings-header glass-card">
        <div>
          <h1>Settings</h1>
          <p>Manage your account and preferences</p>
        </div>
      </header>

      <div className="settings-container">
        {/* Sidebar Tabs */}
        <aside className="settings-sidebar">
          <nav className="settings-nav">
            {tabs.map((tab) => (
              <button
                key={tab.id}
                className={`tab-button ${activeTab === tab.id ? 'active' : ''}`}
                onClick={() => setActiveTab(tab.id)}
                style={{
                  background:
                    activeTab === tab.id
                      ? gradients.activeSlide
                      : 'transparent',
                  color:
                    activeTab === tab.id ? 'white' : colors.text.muted,
                }}
              >
                <span className="tab-icon">{tab.icon}</span>
                <span className="tab-label">{tab.label}</span>
              </button>
            ))}
          </nav>
        </aside>

        {/* Main Content */}
        <main className="settings-main">
          {/* Account Settings */}
          {activeTab === 'account' && (
            <section className="settings-section glass-card">
              <div className="section-header">
                <h2>Account Settings</h2>
                <p>Update your profile information</p>
              </div>

              <div className="profile-avatar-section">
                <div className="avatar-container">
                  <div className="avatar-large">👤</div>
                  <button className="btn-avatar-change">Change Avatar</button>
                </div>
              </div>

              <div className="settings-form">
                <div className="form-group">
                  <label>Full Name</label>
                  <input
                    type="text"
                    value={settings.profileName}
                    onChange={(e) =>
                      handleSettingChange('profileName', e.target.value)
                    }
                  />
                </div>

                <div className="form-group">
                  <label>Email Address</label>
                  <input
                    type="email"
                    value={settings.email}
                    onChange={(e) =>
                      handleSettingChange('email', e.target.value)
                    }
                  />
                </div>

                <div className="form-group">
                  <label>Phone Number</label>
                  <input
                    type="tel"
                    value={settings.phone}
                    onChange={(e) =>
                      handleSettingChange('phone', e.target.value)
                    }
                  />
                </div>

                <div className="form-group">
                  <label>Bio</label>
                  <textarea
                    value={settings.bio}
                    onChange={(e) =>
                      handleSettingChange('bio', e.target.value)
                    }
                    rows={4}
                  />
                </div>

                <div className="form-actions">
                  <button className="btn btn-primary">Save Changes</button>
                  <button className="btn btn-secondary">Cancel</button>
                </div>
              </div>
            </section>
          )}

          {/* Security Settings */}
          {activeTab === 'security' && (
            <section className="settings-section glass-card">
              <div className="section-header">
                <h2>Security Settings</h2>
                <p>Keep your account safe and secure</p>
              </div>

              <div className="settings-form">
                <div className="security-item">
                  <div className="security-info">
                    <h3>Password</h3>
                    <p>Change your password regularly to keep your account secure</p>
                  </div>
                  <button className="btn btn-secondary">Change Password</button>
                </div>

                <div className="divider"></div>

                <div className="security-item">
                  <div className="security-info">
                    <h3>Two-Factor Authentication</h3>
                    <p>Add an extra layer of security with 2FA</p>
                  </div>
                  <button className="btn btn-primary">Enable 2FA</button>
                </div>

                <div className="divider"></div>

                <div className="security-item">
                  <div className="security-info">
                    <h3>Active Sessions</h3>
                    <p>Manage all devices connected to your account</p>
                  </div>
                  <button className="btn btn-secondary">View Sessions</button>
                </div>

                <div className="divider"></div>

                <div className="security-item">
                  <div className="security-info">
                    <h3>Login History</h3>
                    <p>Review recent login activity and locations</p>
                  </div>
                  <button className="btn btn-secondary">View History</button>
                </div>

                <div className="divider"></div>

                <div className="security-item">
                  <div className="security-info">
                    <h3>Delete Account</h3>
                    <p>Permanently delete your account and all associated data</p>
                  </div>
                  <button className="btn btn-danger">Delete Account</button>
                </div>
              </div>
            </section>
          )}

          {/* Notifications Settings */}
          {activeTab === 'notifications' && (
            <section className="settings-section glass-card">
              <div className="section-header">
                <h2>Notification Preferences</h2>
                <p>Control how you receive updates</p>
              </div>

              <div className="settings-form">
                <div className="notification-item">
                  <div className="notification-info">
                    <h3>Email Notifications</h3>
                    <p>Receive notifications via email</p>
                  </div>
                  <label className="toggle">
                    <input
                      type="checkbox"
                      checked={settings.notifications.emailNotifications}
                      onChange={(e) =>
                        handleNotificationChange(
                          'emailNotifications',
                          e.target.checked
                        )
                      }
                    />
                    <span className="toggle-slider"></span>
                  </label>
                </div>

                <div className="divider"></div>

                <div className="notification-item">
                  <div className="notification-info">
                    <h3>Push Notifications</h3>
                    <p>Receive push notifications on your devices</p>
                  </div>
                  <label className="toggle">
                    <input
                      type="checkbox"
                      checked={settings.notifications.pushNotifications}
                      onChange={(e) =>
                        handleNotificationChange(
                          'pushNotifications',
                          e.target.checked
                        )
                      }
                    />
                    <span className="toggle-slider"></span>
                  </label>
                </div>

                <div className="divider"></div>

                <div className="notification-item">
                  <div className="notification-info">
                    <h3>Marketing Emails</h3>
                    <p>Receive promotional content and offers</p>
                  </div>
                  <label className="toggle">
                    <input
                      type="checkbox"
                      checked={settings.notifications.marketingEmails}
                      onChange={(e) =>
                        handleNotificationChange(
                          'marketingEmails',
                          e.target.checked
                        )
                      }
                    />
                    <span className="toggle-slider"></span>
                  </label>
                </div>

                <div className="divider"></div>

                <div className="notification-item">
                  <div className="notification-info">
                    <h3>Security Alerts</h3>
                    <p>Get alerts about suspicious activity</p>
                  </div>
                  <label className="toggle">
                    <input
                      type="checkbox"
                      checked={settings.notifications.securityAlerts}
                      onChange={(e) =>
                        handleNotificationChange(
                          'securityAlerts',
                          e.target.checked
                        )
                      }
                    />
                    <span className="toggle-slider"></span>
                  </label>
                </div>

                <div className="form-actions">
                  <button className="btn btn-primary">Save Preferences</button>
                </div>
              </div>
            </section>
          )}

          {/* Privacy Settings */}
          {activeTab === 'privacy' && (
            <section className="settings-section glass-card">
              <div className="section-header">
                <h2>Privacy Settings</h2>
                <p>Control who can see your information</p>
              </div>

              <div className="settings-form">
                <div className="form-group">
                  <label>Profile Visibility</label>
                  <select
                    value={settings.privacy.profileVisibility}
                    onChange={(e) =>
                      handlePrivacyChange('profileVisibility', e.target.value)
                    }
                  >
                    <option value="public">Public</option>
                    <option value="private">Private</option>
                    <option value="connections">Connections Only</option>
                  </select>
                </div>

                <div className="divider"></div>

                <div className="privacy-item">
                  <div className="privacy-info">
                    <h3>Show Trust Score</h3>
                    <p>Allow others to see your trust score</p>
                  </div>
                  <label className="toggle">
                    <input
                      type="checkbox"
                      checked={settings.privacy.showTrustScore}
                      onChange={(e) =>
                        handlePrivacyChange('showTrustScore', e.target.checked)
                      }
                    />
                    <span className="toggle-slider"></span>
                  </label>
                </div>

                <div className="divider"></div>

                <div className="privacy-item">
                  <div className="privacy-info">
                    <h3>Show Activity Status</h3>
                    <p>Let others see when you're online</p>
                  </div>
                  <label className="toggle">
                    <input
                      type="checkbox"
                      checked={settings.privacy.showActivity}
                      onChange={(e) =>
                        handlePrivacyChange('showActivity', e.target.checked)
                      }
                    />
                    <span className="toggle-slider"></span>
                  </label>
                </div>

                <div className="divider"></div>

                <div className="privacy-item">
                  <div className="privacy-info">
                    <h3>Allow Direct Messages</h3>
                    <p>Let anyone send you direct messages</p>
                  </div>
                  <label className="toggle">
                    <input
                      type="checkbox"
                      checked={settings.privacy.allowMessages}
                      onChange={(e) =>
                        handlePrivacyChange('allowMessages', e.target.checked)
                      }
                    />
                    <span className="toggle-slider"></span>
                  </label>
                </div>

                <div className="form-actions">
                  <button className="btn btn-primary">Save Changes</button>
                </div>
              </div>
            </section>
          )}

          {/* Preferences Settings */}
          {activeTab === 'preferences' && (
            <section className="settings-section glass-card">
              <div className="section-header">
                <h2>Preferences</h2>
                <p>Customize your experience</p>
              </div>

              <div className="settings-form">
                <div className="form-group">
                  <label>Language</label>
                  <select
                    value={settings.language}
                    onChange={(e) =>
                      handleSettingChange('language', e.target.value)
                    }
                  >
                    <option>English</option>
                    <option>Spanish</option>
                    <option>French</option>
                    <option>German</option>
                    <option>Chinese</option>
                  </select>
                </div>

                <div className="form-group">
                  <label>Timezone</label>
                  <select
                    value={settings.timezone}
                    onChange={(e) =>
                      handleSettingChange('timezone', e.target.value)
                    }
                  >
                    <option>Eastern Time</option>
                    <option>Central Time</option>
                    <option>Mountain Time</option>
                    <option>Pacific Time</option>
                    <option>UTC</option>
                  </select>
                </div>

                <div className="form-group">
                  <label>Theme</label>
                  <select
                    value={settings.theme}
                    onChange={(e) =>
                      handleSettingChange('theme', e.target.value)
                    }
                  >
                    <option>Dark</option>
                    <option>Light</option>
                    <option>Auto (System)</option>
                  </select>
                </div>

                <div className="divider"></div>

                <div className="form-group">
                  <h3>Data & Privacy</h3>
                  <button className="btn btn-secondary" style={{ marginTop: '8px' }}>
                    📥 Download My Data
                  </button>
                </div>

                <div className="form-actions">
                  <button className="btn btn-primary">Save Preferences</button>
                </div>
              </div>
            </section>
          )}
        </main>
      </div>
    </div>
  );
};

export default Settings;
