import { useState, useRef, useEffect } from 'react';
import ReactMarkdown from 'react-markdown';
import './App.css';
import config from './config';

function App() {
  const [messages, setMessages] = useState([]);
  const [input, setInput] = useState('');
  const [isLoading, setIsLoading] = useState(false);
  const [conversationId, setConversationId] = useState(null);
  const messagesEndRef = useRef(null);
  const lastAssistantRef = useRef(null);

  const scrollToBottom = () => {
    messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' });
  };

  const scrollToLastAssistant = () => {
    lastAssistantRef.current?.scrollIntoView({ behavior: 'smooth', block: 'start' });
  };

  useEffect(() => {
    if (messages.length === 0) return;
    
    const lastMessage = messages[messages.length - 1];
    if (lastMessage.role === 'assistant') {
      scrollToLastAssistant();
    } else {
      scrollToBottom();
    }
  }, [messages]);

  useEffect(() => {
    if (isLoading) {
      scrollToBottom();
    }
  }, [isLoading]);

  const startConversation = async () => {
    try {
      const response = await fetch(`${config.API_URL}/api/chat/conversation/start`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
      });

      if (!response.ok) {
        throw new Error('Failed to start conversation');
      }

      const data = await response.json();
      setConversationId(data.conversationId);
      return data.conversationId;
    } catch (error) {
      console.error('Error starting conversation:', error);
      return null;
    }
  };

  const startNewChat = () => {
    setConversationId(null);
    setMessages([]);
  };

  const sendMessage = async (e) => {
    e.preventDefault();
    if (!input.trim() || isLoading) return;

    const userMessage = input.trim();
    setInput('');
    
    // Add user message to chat
    setMessages(prev => [...prev, { role: 'user', content: userMessage }]);
    setIsLoading(true);

    try {
      // Start a new conversation if we don't have one
      let currentConversationId = conversationId;
      if (!currentConversationId) {
        currentConversationId = await startConversation();
      }

      const response = await fetch(`${config.API_URL}/api/chat`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ 
          message: userMessage,
          conversationId: currentConversationId
        }),
      });

      if (!response.ok) {
        throw new Error('Failed to get response');
      }

      const data = await response.json();
      
      // Update conversation ID from response if provided
      if (data.conversationId) {
        setConversationId(data.conversationId);
      }
      
      // Add assistant message to chat
      setMessages(prev => [...prev, { role: 'assistant', content: data.message }]);
    } catch (error) {
      console.error('Error:', error);
      setMessages(prev => [...prev, { 
        role: 'assistant', 
        content: 'Sorry, I encountered an error. Please try again.' 
      }]);
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className="scroll-wrapper">
      <div className="app">
        {messages.length > 0 && (
          <button 
            type="button" 
            className="new-chat-button" 
            onClick={startNewChat}
            disabled={isLoading}
          >
            New chat
          </button>
        )}
        <div className="chat-container">
        {messages.length === 0 ? (
          <div className="welcome">
            <h1>What do you want to know about Azure?</h1>
          </div>
        ) : (
          <div className="messages">
            {messages.map((msg, index) => (
              <div 
                key={index} 
                className={`message ${msg.role}`}
                ref={msg.role === 'assistant' && index === messages.length - 1 ? lastAssistantRef : null}
              >
                <div className="message-content">
                  <ReactMarkdown>{msg.content}</ReactMarkdown>
                </div>
              </div>
            ))}
            {isLoading && (
              <div className="message assistant">
                <div className="message-content loading">
                  <span></span>
                  <span></span>
                  <span></span>
                </div>
              </div>
            )}
            <div ref={messagesEndRef} />
          </div>
        )}
        
        <form className="input-form" onSubmit={sendMessage}>
          <div className="input-container">
            <textarea
              value={input}
              onChange={(e) => setInput(e.target.value)}
              onKeyDown={(e) => {
                if (e.key === 'Enter' && !e.shiftKey) {
                  e.preventDefault();
                  sendMessage(e);
                }
              }}
              placeholder="Ask anything"
              disabled={isLoading}
              rows={1}
            />
            <button type="submit" className="icon-button send" disabled={isLoading || !input.trim()}>
              <span>⬆</span>
            </button>
          </div>
        </form>
        </div>
      </div>
    </div>
  );
}

export default App;
