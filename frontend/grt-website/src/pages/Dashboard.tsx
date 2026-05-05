import React from 'react';
import { useAuth } from '../contexts/AuthContext';
import { UserJourneyDashboard } from '../components/Dashboard/UserJourneyDashboard';
import { TrustScoreDisplay } from '../components/Dashboard/TrustScoreDisplay';

const Dashboard: React.FC = () => {
  const { user, logout } = useAuth();

  if (!user) {
    return <div>Please log in to view your dashboard.</div>;
  }

  return (
    <div className="dashboard-page">
      <header>
        <h2>Welcome, {user.firstName}!</h2>
        <button onClick={logout}>Logout</button>
      </header>
      <div className="dashboard-content">
        <UserJourneyDashboard userId={user.id} />
        <TrustScoreDisplay userId={user.id} />
      </div>
    </div>
  );
};

export default Dashboard;