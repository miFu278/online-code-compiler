import { useState, useEffect } from 'react';
import Editor from '@monaco-editor/react';
import axios from 'axios';
import './App.css';

const API_BASE_URL = 'http://localhost:5001/api/CodeExecution';

const CODE_SAMPLES = {
  Python: `print('Hello from Python!')
for i in range(5):
    print(f'Number: {i}')

# Calculate sum
numbers = [1, 2, 3, 4, 5]
total = sum(numbers)
print(f'Sum: {total}')`,
  
  Java: `public class Main {
    public static void main(String[] args) {
        System.out.println("Hello from Java!");
        for (int i = 0; i < 5; i++) {
            System.out.println("Number: " + i);
        }
    }
}`,
  
  CSharp: `using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Hello from C#!");
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"Number: {i}");
        }
    }
}`,
  
  JavaScript: `console.log('Hello from JavaScript!');
for (let i = 0; i < 5; i++) {
    console.log(\`Number: \${i}\`);
}

const numbers = [1, 2, 3, 4, 5];
const sum = numbers.reduce((a, b) => a + b, 0);
console.log(\`Sum: \${sum}\`);`
};

function App() {
  const [languages, setLanguages] = useState([]);
  const [selectedLanguage, setSelectedLanguage] = useState('Python');
  const [code, setCode] = useState(CODE_SAMPLES.Python);
  const [output, setOutput] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);
  const [executionInfo, setExecutionInfo] = useState(null);

  useEffect(() => {
    fetchLanguages();
  }, []);

  const fetchLanguages = async () => {
    try {
      const response = await axios.get(`${API_BASE_URL}/languages`);
      setLanguages(response.data);
    } catch (err) {
      console.error('Error fetching languages:', err);
      setLanguages(['Python', 'Java', 'CSharp', 'JavaScript']);
    }
  };

  const handleLanguageChange = (lang) => {
    setSelectedLanguage(lang);
    setCode(CODE_SAMPLES[lang] || '');
    setOutput('');
    setError('');
    setExecutionInfo(null);
  };

  const executeCode = async () => {
    if (!code.trim()) {
      setError('Please enter some code to execute');
      return;
    }

    setLoading(true);
    setOutput('');
    setError('');
    setExecutionInfo(null);

    let pollInterval = null;
    let timeoutId = null;

    try {
      const executeResponse = await axios.post(`${API_BASE_URL}/execute`, {
        language: selectedLanguage,
        sourceCode: code
      });

      const executionId = executeResponse.data.executionId;
      
      // Set timeout (30 seconds)
      timeoutId = setTimeout(() => {
        if (pollInterval) {
          clearInterval(pollInterval);
        }
        setLoading(false);
        setError('⏱️ Execution timeout: Code took too long to execute (>30s)');
        setExecutionInfo({
          status: 'Failed',
          timeRunning: '00:00:30+',
          linesOfCode: code.split('\n').length,
          startTime: new Date().toISOString()
        });
      }, 30000);
      
      // Poll for status
      let attempts = 0;
      const maxAttempts = 30;
      pollInterval = setInterval(async () => {
        attempts++;
        
        try {
          const statusResponse = await axios.get(`${API_BASE_URL}/status/${executionId}`);
          const status = statusResponse.data;

          if (status.status === 'Completed' || status.status === 'Failed') {
            clearInterval(pollInterval);
            clearTimeout(timeoutId);
            setLoading(false);
            
            setExecutionInfo({
              status: status.status,
              timeRunning: status.timeRunning,
              linesOfCode: status.linesOfCode,
              startTime: status.startTime
            });

            if (status.output) {
              setOutput(status.output);
            }
            
            if (status.error) {
              setError(status.error);
            }
          } else if (attempts >= maxAttempts) {
            clearInterval(pollInterval);
            clearTimeout(timeoutId);
            setLoading(false);
            setError('⏱️ Execution timeout: Unable to get execution result');
          }
        } catch (err) {
          if (attempts >= maxAttempts) {
            clearInterval(pollInterval);
            clearTimeout(timeoutId);
            setLoading(false);
            setError('❌ Error checking execution status');
          }
        }
      }, 1000);

    } catch (err) {
      if (timeoutId) clearTimeout(timeoutId);
      if (pollInterval) clearInterval(pollInterval);
      setLoading(false);
      setError(err.response?.data?.message || err.message || '❌ Error executing code');
    }
  };

  return (
    <div className="app">
      <header className="header">
        <h1>🚀 Code Compiler</h1>
        <p>Test your code in multiple languages</p>
      </header>

      <div className="container">
        <div className="editor-section">
          <div className="toolbar">
            <div className="language-selector">
              {languages.map(lang => (
                <button
                  key={lang}
                  className={`lang-btn ${selectedLanguage === lang ? 'active' : ''}`}
                  onClick={() => handleLanguageChange(lang)}
                >
                  {lang}
                </button>
              ))}
            </div>
            <button 
              className="run-btn" 
              onClick={executeCode}
              disabled={loading}
            >
              {loading ? '⏳ Running...' : '▶️ Run Code'}
            </button>
          </div>

          <div className="editor-wrapper">
            <Editor
              height="500px"
              language={selectedLanguage.toLowerCase()}
              value={code}
              onChange={(value) => setCode(value || '')}
              theme="vs-dark"
              options={{
                minimap: { enabled: false },
                fontSize: 14,
                lineNumbers: 'on',
                scrollBeyondLastLine: false,
                automaticLayout: true,
              }}
            />
          </div>
        </div>

        <div className="output-section">
          {executionInfo && (
            <div className="execution-info">
              <div className="info-item">
                <span className="label">Status:</span>
                <span className={`status ${executionInfo.status.toLowerCase()}`}>
                  {executionInfo.status}
                </span>
              </div>
              <div className="info-item">
                <span className="label">Time:</span>
                <span>{executionInfo.timeRunning}</span>
              </div>
              <div className="info-item">
                <span className="label">Lines:</span>
                <span>{executionInfo.linesOfCode}</span>
              </div>
            </div>
          )}

          <div className="output-wrapper">
            <h3>Output</h3>
            {loading && <div className="loading">Executing code...</div>}
            {output && (
              <pre className="output">{output}</pre>
            )}
            {error && (
              <pre className="error">{error}</pre>
            )}
            {!loading && !output && !error && (
              <div className="placeholder">Run your code to see output here</div>
            )}
          </div>
        </div>
      </div>
    </div>
  );
}

export default App;
