import React, { useState, useEffect } from 'react';
import { colors, gradients, spacing, borderRadius } from '../theme';
import './Home.css';

const Home: React.FC = () => {
  const [scrollY, setScrollY] = useState(0);

  useEffect(() => {
    const handleScroll = () => {
      setScrollY(window.scrollY);
    };

    window.addEventListener('scroll', handleScroll);
    return () => window.removeEventListener('scroll', handleScroll);
  }, []);

  return (
    <div className="home-container">
      {/* Hero Section */}
      <section className="hero">
        <div className="hero-background">
          <div className="hero-glow"></div>
          <div className="hero-glow-secondary"></div>
        </div>

        <div className="hero-content" style={{ transform: `translateY(${scrollY * 0.5}px)` }}>
          <div className="hero-badge">
            <span style={{ color: colors.accent.cyan }}>✨ Powered by AI</span>
          </div>

          <h1 className="hero-title">
            Next Generation
            <br />
            <span className="gradient-text">Professional Network</span>
          </h1>

          <p className="hero-subtitle">
            Connect, collaborate, and grow with GRT Torch Bearer. Powered by advanced trust scoring and AI-driven insights.
          </p>

          <div className="hero-cta">
            <button className="btn btn-primary">Get Started</button>
            <button className="btn btn-secondary">Learn More</button>
          </div>

          <div className="hero-stats">
            <div className="stat">
              <div className="stat-value">10K+</div>
              <div className="stat-label">Active Users</div>
            </div>
            <div className="stat">
              <div className="stat-value">500+</div>
              <div className="stat-label">Partnerships</div>
            </div>
            <div className="stat">
              <div className="stat-value">99.9%</div>
              <div className="stat-label">Uptime</div>
            </div>
          </div>
        </div>
      </section>

      {/* Features Section */}
      <section className="features">
        <div className="section-header">
          <h2>Powerful Features</h2>
          <p>Everything you need to build meaningful professional connections</p>
        </div>

        <div className="features-grid">
          {/* Feature Cards */}
          {[
            {
              icon: '🤖',
              title: 'AI-Powered Matching',
              description: 'Intelligent algorithm connects you with the right opportunities',
            },
            {
              icon: '🛡️',
              title: 'Trust Scoring System',
              description: 'Transparent, real-time trust metrics for all interactions',
            },
            {
              icon: '💼',
              title: 'Business Vault',
              description: 'Secure storage for your important business documents',
            },
            {
              icon: '📊',
              title: 'Advanced Analytics',
              description: 'Real-time insights into your professional growth',
            },
            {
              icon: '🌐',
              title: 'Global Marketplace',
              description: 'Access opportunities from around the world',
            },
            {
              icon: '🔐',
              title: 'Enterprise Security',
              description: 'Bank-level encryption for all your data',
            },
          ].map((feature, idx) => (
            <div key={idx} className="feature-card glass-card">
              <div className="feature-icon">{feature.icon}</div>
              <h3>{feature.title}</h3>
              <p>{feature.description}</p>
            </div>
          ))}
        </div>
      </section>

      {/* Chat Preview Section */}
      <section className="chat-preview">
        <div className="section-header">
          <h2>AI Chat Assistant</h2>
          <p>Get instant insights and guidance from our advanced AI</p>
        </div>

        <div className="chat-preview-container glass-card">
          <div className="chat-messages">
            <div className="message ai-message">
              <div className="message-avatar">🤖</div>
              <div className="message-content">
                <p>Hello! I'm your GRT Torch Bearer AI assistant. How can I help you today?</p>
              </div>
            </div>

            <div className="message user-message">
              <div className="message-content">
                <p>What networking features does the platform offer?</p>
              </div>
              <div className="message-avatar">👤</div>
            </div>

            <div className="message ai-message">
              <div className="message-avatar">🤖</div>
              <div className="message-content">
                <p>
                  GRT Torch Bearer offers AI-powered matching, trust scoring, business partnerships, and a global marketplace. Would you like more details on any of these?
                </p>
              </div>
            </div>
          </div>

          <div className="chat-preview-input">
            <input type="text" placeholder="Ask me anything..." />
            <button className="btn btn-primary btn-sm">Send</button>
          </div>
        </div>
      </section>

      {/* CTA Section */}
      <section className="cta-section">
        <div className="cta-content">
          <h2>Ready to Transform Your Network?</h2>
          <p>Join thousands of professionals using GRT Torch Bearer</p>
          <button className="btn btn-primary btn-lg">Start Free Today</button>
        </div>
      </section>
    </div>
  );
};

export default Home;
