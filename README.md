# 🚀 Online Code Compiler

Một ứng dụng web cho phép compile và chạy code trực tuyến với nhiều ngôn ngữ lập trình khác nhau.

## ✨ Tính năng

- 🎯 Hỗ trợ nhiều ngôn ngữ: **Python**, **Java**, **C#**, **JavaScript**
- 💻 Code editor với syntax highlighting (Monaco Editor)
- ⚡ Real-time execution và hiển thị kết quả
- 📊 Hiển thị thông tin execution: status, time, lines of code
- 🎨 Giao diện đẹp với dark theme
- ⏱️ Timeout protection (30 giây)
- 🔄 Code samples có sẵn cho mỗi ngôn ngữ

## 🏗️ Kiến trúc

```
online-code-compiler/
├── client/          # React + Vite frontend
├── server/          # ASP.NET Core backend
└── README.md
```

### Backend (ASP.NET Core)
- **Framework**: .NET 8.0
- **Database**: PostgreSQL với Entity Framework Core
- **Docker**: Sử dụng Docker containers để execute code an toàn
- **SignalR**: Real-time communication (optional)
- **API**: RESTful API

### Frontend (React + Vite)
- **Framework**: React 19
- **Build tool**: Vite (Rolldown)
- **Editor**: Monaco Editor
- **HTTP Client**: Axios
- **Styling**: CSS3 với dark theme

## 🚀 Cài đặt và Chạy

### Yêu cầu
- Node.js 18+
- .NET 8.0 SDK
- PostgreSQL
- Docker Desktop

### 1. Clone repository
```bash
git clone <repository-url>
cd online-code-compiler
```

### 2. Setup Backend

```bash
cd server

# Restore dependencies
dotnet restore

# Update database connection string trong appsettings.json
# Sau đó chạy migrations
dotnet ef database update

# Chạy server
dotnet run
```

Server sẽ chạy tại: `http://localhost:5001`

### 3. Setup Frontend

```bash
cd client

# Install dependencies
npm install

# Chạy development server
npm run dev
```

Client sẽ chạy tại: `http://localhost:5173`

## 📡 API Endpoints

### Base URL
```
http://localhost:5001/api/CodeExecution
```

### Endpoints

#### 1. Get Supported Languages
```http
GET /languages
```

**Response:**
```json
["Python", "Java", "CSharp", "JavaScript"]
```

#### 2. Execute Code
```http
POST /execute
Content-Type: application/json

{
  "language": "Python",
  "sourceCode": "print('Hello World!')"
}
```

**Response:**
```json
{
  "executionId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "status": "Pending",
  "message": "Code execution started"
}
```

#### 3. Get Execution Status
```http
GET /status/{executionId}
```

**Response:**
```json
{
  "executionId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "status": "Completed",
  "startTime": "2025-10-31T10:30:00Z",
  "timeRunning": "00:00:02.5",
  "linesOfCode": 5,
  "output": "Hello World!\n",
  "error": null
}
```

## 🧪 Test API

### Sử dụng REST Client (VS Code)
1. Cài extension "REST Client"
2. Mở file `server/test-api-requests.http`
3. Click "Send Request" để test

### Sử dụng cURL

```bash
# Get languages
curl http://localhost:5001/api/CodeExecution/languages

# Execute Python code
curl -X POST http://localhost:5001/api/CodeExecution/execute \
  -H "Content-Type: application/json" \
  -d "{\"language\":\"Python\",\"sourceCode\":\"print('Hello!')\"}"

# Get status
curl http://localhost:5001/api/CodeExecution/status/{executionId}
```

## 🔧 Configuration

### Backend Configuration (appsettings.json)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=codecompiler;Username=postgres;Password=yourpassword"
  },
  "AllowedOrigins": [
    "http://localhost:5173",
    "http://localhost:3000"
  ]
}
```

### Frontend Configuration
API base URL được cấu hình trong `client/src/App.jsx`:
```javascript
const API_BASE_URL = 'http://localhost:5001/api/CodeExecution';
```

## 🐳 Docker

Backend sử dụng Docker để execute code trong isolated containers. Đảm bảo Docker Desktop đang chạy.

## 📝 Code Samples

Mỗi ngôn ngữ đều có code sample mặc định:

- **Python**: Loops, list operations, calculations
- **Java**: Basic class với loops
- **C#**: Console application với string interpolation
- **JavaScript**: Array operations, reduce function

## 🛡️ Security

- Code được execute trong Docker containers isolated
- Timeout protection (30 giây)
- Input validation
- CORS configuration

## 🎨 UI Features

- **Monaco Editor**: Code editor giống VS Code
- **Syntax Highlighting**: Tự động theo ngôn ngữ
- **Dark Theme**: Giao diện tối dễ nhìn
- **Responsive**: Hoạt động tốt trên mobile
- **Real-time Feedback**: Hiển thị status ngay lập tức

## 📦 Dependencies

### Backend
- ASP.NET Core 8.0
- Entity Framework Core
- Npgsql (PostgreSQL)
- Docker.DotNet
- SignalR

### Frontend
- React 19
- Vite
- Monaco Editor
- Axios

## 🤝 Contributing

1. Fork repository
2. Tạo feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to branch (`git push origin feature/AmazingFeature`)
5. Mở Pull Request

## 📄 License

MIT License

## 👨‍💻 Author

Phúc Trần

## 🐛 Known Issues

- Execution timeout cố định 30 giây
- Chưa hỗ trợ input từ user
- Chưa có file upload

## 🔮 Future Improvements

- [ ] Thêm nhiều ngôn ngữ (C++, Go, Rust, PHP)
- [ ] Support input từ user
- [ ] File upload và multi-file projects
- [ ] Code sharing với URL
- [ ] Syntax error detection trước khi execute
- [ ] Code formatting
- [ ] Theme customization
- [ ] Execution history
- [ ] User authentication
- [ ] Rate limiting

## 📞 Support

Nếu có vấn đề, hãy tạo issue trên GitHub hoặc liên hệ qua email.

---

Made with ❤️ using React, .NET, and Docker
