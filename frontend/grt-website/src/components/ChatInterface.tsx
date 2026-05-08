import React, { useState, useRef, useEffect } from 'react';
import { colors, gradients } from '../theme';
import './ChatInterface.css';

interface Message {
  id: string;
  type: 'user' | 'ai';
  content: string;
  timestamp: Date;
  imageUrl?: string;
}

const ChatInterface: React.FC = () => {
  const [messages, setMessages] = useState<Message[]>([
    {
      id: '1',
      type: 'ai',
      content: 'Welcome to GRT Torch Bearer AI Assistant! I can help you with insights, guidance, and information. How can I assist you today?',
      timestamp: new Date(),
    },
  ]);

  const [inputValue, setInputValue] = useState('');
  const [isLoading, setIsLoading] = useState(false);
  const [selectedSlide, setSelectedSlide] = useState(0);
  const messagesEndRef = useRef<HTMLDivElement>(null);

  const slideOptions = [
    { id: 'market', label: 'Market Insights', icon: '📊' },
    { id: 'network', label: 'Network Tips', icon: '🤝' },
    { id: 'growth', label: 'Growth Strategies', icon: '📈' },
    { id: 'trust', label: 'Trust Scoring', icon: '🛡️' },
    { id: 'business', label: 'Business Ideas', icon: '💼' },
  ];

  const quickPrompts = [
    'What are today\'s market trends?',
    'How can I improve my trust score?',
    'Show me networking best practices',
    'What partnerships are available?',
  ];

  useEffect(() => {
    messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' });
  }, [messages]);

  const handleSendMessage = async () => {
    if (!inputValue.trim()) return;

    // Add user message
    const userMessage: Message = {
      id: Date.now().toString(),
      type: 'user',
      content: inputValue,
      timestamp: new Date(),
    };

    setMessages((prev) => [...prev, userMessage]);
    setInputValue('');
    setIsLoading(true);

    // Simulate AI response
    setTimeout(() => {
      const aiMessage: Message = {
        id: (Date.now() + 1).toString(),
        type: 'ai',
        content: `Great question! I'm processing your request about "${inputValue}". This is a simulated response from the GRT AI. In production, this would connect to your backend API for real insights.`,
        timestamp: new Date(),
      };

      setMessages((prev) => [...prev, aiMessage]);
      setIsLoading(false);
    }, 1500);
  };

  const handleQuickPrompt = (prompt: string) => {
    setInputValue(prompt);
  };

  return (
    <div className="chat-interface">
      {/* Sidebar - Slide Selector */}
      <aside className="chat-sidebar">
        <div className="sidebar-header">
          <h3>Chat Modes</h3>
        </div>

        <div className="slide-selector">
          {slideOptions.map((option, idx) => (
            <button
              key={option.id}
              className={`slide-option ${selectedSlide === idx ? 'active' : ''}`}
              onClick={() => setSelectedSlide(idx)}
              style={{
                background:
                  selectedSlide === idx
                    ? gradients.activeSlide
                    : 'transparent',
                color:
                  selectedSlide === idx ? 'white' : colors.text.muted,
                boxShadow:
                  selectedSlide === idx
                    ? `0 0 20px ${colors.glow.blue}`
                    : 'none',
              }}
            >
              <span className="slide-icon">{option.icon}</span>
              <span className="slide-label">{option.label}</span>
            </button>
          ))}
        </div>

        <div className="sidebar-section">
          <h4>Settings</h4>
          <div className="settings-toggle">
            <label>
              <input type="checkbox" defaultChecked />
              <span>Auto-save responses</span>
            </label>
            <label>
              <input type="checkbox" defaultChecked />
              <span>Enable notifications</span>
            </label>
            <label>
              <input type="checkbox" />
              <span>Dark mode (always on)</span>
            </label>
          </div>
        </div>
      </aside>

      {/* Main Chat Area */}
      <div className="chat-main">
        {/* Header */}
        <header className="chat-header glass-card">
          <div className="chat-header-content">
            <div className="header-info">
              <h2>GRT AI Assistant</h2>
              <span className="status-badge">
                <span className="status-dot"></span>
                Online
              </span>
            </div>
            <button className="btn-icon">⚙️</button>
          </div>
        </header>

        {/* Messages Area */}
        <div className="chat-container">
          <div className="messages-list">
            {messages.map((msg) => (
              <div
                key={msg.id}
                className={`message-wrapper ${msg.type}`}
              >
                <div className={`message-bubble ${msg.type}`}>
                  {msg.type === 'ai' && (
                    <div className="message-avatar">🤖</div>
                  )}

                  <div className="message-body">
                    <div className="message-content">{msg.content}</div>
                    <span className="message-time">
                      {msg.timestamp.toLocaleTimeString([], {
                        hour: '2-digit',
                        minute: '2-digit',
                      })}
                    </span>
                  </div>

                  {msg.type === 'user' && (
                    <div className="message-avatar">👤</div>
                  )}
                </div>
              </div>
            ))}

            {isLoading && (
              <div className="message-wrapper ai">
                <div className="message-bubble ai">
                  <div className="message-avatar">🤖</div>
                  <div className="message-body">
                    <div className="loading-dots">
                      <span></span>
                      <span></span>
                      <span></span>
                    </div>
                  </div>
                </div>
              </div>
            )}

            <div ref={messagesEndRef} />
          </div>

          {/* Quick Prompts */}
          {messages.length <= 2 && (
            <div className="quick-prompts">
              <p>Quick prompts:</p>
              <div className="prompts-grid">
                {quickPrompts.map((prompt, idx) => (
                  <button
                    key={idx}
                    className="prompt-button"
                    onClick={() => handleQuickPrompt(prompt)}
                  >
                    {prompt}
                  </button>
                ))}
              </div>
            </div>
          )}
        </div>

        {/* Input Area */}
        <div className="chat-input-area glass-card">
          <div className="input-wrapper">
            <input
              type="text"
              placeholder="Ask me anything..."
              value={inputValue}
              onChange={(e) => setInputValue(e.target.value)}
              onKeyPress={(e) => {
                if (e.key === 'Enter' && !e.shiftKey) {
                  e.preventDefault();
                  handleSendMessage();
                }
              }}
            />

            <div className="input-actions">
              <button className="btn-icon" title="Upload image">
                📎
              </button>
              <button
                className="btn-send"
                onClick={handleSendMessage}
                disabled={!inputValue.trim() || isLoading}
              >
                {isLoading ? '⏳' : '➤'}
              </button>
            </div>
          </div>
        </div>
      </div>

      {/* Right Sidebar - Options Panel */}
      <aside className="chat-options-panel">
        <div className="panel-header">
          <h3>Options</h3>
          <button className="btn-icon">✕</button>
        </div>

        <div className="panel-section">
          <h4>Conversation Settings</h4>
          <div className="setting-item">
            <label>AI Model</label>
            <select>
              <option>Advanced (GPT-4)</option>
              <option>Standard (GPT-3.5)</option>
              <option>Lite (GPT-3)</option>
            </select>
          </div>

          <div className="setting-item">
            <label>Temperature</label>
            <input type="range" min="0" max="100" defaultValue="70" />
            <span className="value-display">0.7</span>
          </div>

          <div className="setting-item">
            <label>Max Tokens</label>
            <input type="number" defaultValue="2000" />
          </div>
        </div>

        <div className="panel-section">
          <h4>Response Format</h4>
          <div className="format-buttons">
            <button className="format-btn active">Normal</button>
            <button className="format-btn">Technical</button>
            <button className="format-btn">Brief</button>
            <button className="format-btn">Detailed</button>
          </div>
        </div>

        <div className="panel-section">
          <h4>Clear Conversation</h4>
          <button className="btn btn-secondary" style={{ width: '100%' }}>
            Clear Chat
          </button>
        </div>

        <div className="panel-section">
          <h4>Export Options</h4>
          <button className="btn btn-primary" style={{ width: '100%' }}>
            Export as PDF
          </button>
          <button className="btn btn-secondary" style={{ width: '100%', marginTop: '8px' }}>
            Copy to Clipboard
          </button>
        </div>
      </aside>
    </div>
  );
};

export default ChatInterface;
