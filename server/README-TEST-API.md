# Hướng Dẫn Test API CodeCompiler

## API Endpoints

### Base URL
```
http://localhost:5001/api/CodeExecution
```

**Lưu ý:** API đang chạy trên port 5001 (không phải 5000)

### Endpoints có sẵn:
1. **POST** `/execute` - Thực thi code
2. **GET** `/status/{executionId}` - Lấy trạng thái execution
3. **GET** `/languages` - Lấy danh sách ngôn ngữ được hỗ trợ

## Ngôn Ngữ Được Hỗ Trợ
- Python
- Java
- CSharp
- JavaScript

## Cách Test API

### Option 1: Sử dụng REST Client trong VS Code
1. Cài extension "REST Client" trong VS Code
2. Mở file `test-api-requests.http`
3. Click vào "Send Request" phía trên mỗi request

### Option 2: Sử dụng Postman
1. Import file `test-data-samples.json` để xem các sample requests
2. Tạo request mới với các thông tin từ file JSON

### Option 3: Sử dụng cURL

#### Lấy danh sách ngôn ngữ:
```bash
curl http://localhost:5001/api/CodeExecution/languages
```

#### Execute Python code:
```bash
curl -X POST http://localhost:5001/api/CodeExecution/execute \
  -H "Content-Type: application/json" \
  -d "{\"language\":\"Python\",\"sourceCode\":\"print('Hello World!')\"}"
```

#### Execute Java code:
```bash
curl -X POST http://localhost:5001/api/CodeExecution/execute \
  -H "Content-Type: application/json" \
  -d "{\"language\":\"Java\",\"sourceCode\":\"public class Main { public static void main(String[] args) { System.out.println(\\\"Hello Java!\\\"); } }\"}"
```

#### Lấy status của execution:
```bash
curl http://localhost:5001/api/CodeExecution/status/{executionId}
```

## Request Format

### Execute Code Request
```json
{
  "language": "Python",
  "sourceCode": "print('Hello World!')"
}
```

### Execute Code Response
```json
{
  "executionId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "status": "Pending",
  "message": "Code execution started"
}
```

### Execution Status Response
```json
{
  "executionId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "status": "Completed",
  "startTime": "2025-10-31T10:30:00Z",
  "timeRunning": "00:00:02.5",
  "linesOfCode": 5,
  "output": "Hello World!\nNumber: 0\nNumber: 1\n...",
  "error": null
}
```

## Test Cases Mẫu

### 1. Python - Hello World
```json
{
  "language": "Python",
  "sourceCode": "print('Hello from Python!')\nfor i in range(5):\n    print(f'Number: {i}')"
}
```

### 2. Java - Basic Loop
```json
{
  "language": "Java",
  "sourceCode": "public class Main {\n    public static void main(String[] args) {\n        System.out.println(\"Hello from Java!\");\n        for (int i = 0; i < 5; i++) {\n            System.out.println(\"Number: \" + i);\n        }\n    }\n}"
}
```

### 3. C# - Console Output
```json
{
  "language": "CSharp",
  "sourceCode": "using System;\n\nclass Program\n{\n    static void Main()\n    {\n        Console.WriteLine(\"Hello from C#!\");\n        for (int i = 0; i < 5; i++)\n        {\n            Console.WriteLine($\"Number: {i}\");\n        }\n    }\n}"
}
```

### 4. JavaScript - Array Operations
```json
{
  "language": "JavaScript",
  "sourceCode": "console.log('Hello from JavaScript!');\nconst numbers = [1, 2, 3, 4, 5];\nconst sum = numbers.reduce((a, b) => a + b, 0);\nconsole.log(`Sum: ${sum}`);"
}
```

### 5. Python - Error Case (để test error handling)
```json
{
  "language": "Python",
  "sourceCode": "print('This will cause an error')\nundefined_variable\nprint('This line will not execute')"
}
```

## Lưu Ý Khi Test

1. **Database**: Đảm bảo PostgreSQL đang chạy và connection string đúng
2. **Docker**: API sử dụng Docker để execute code, cần có Docker Desktop running
3. **SignalR**: API có SignalR hub tại `/hubs/execution` để nhận real-time updates
4. **CORS**: API cho phép requests từ `localhost:5173` và `localhost:3000`

## Kiểm Tra Health
```bash
curl http://localhost:5001/health
```

## Swagger UI
Khi chạy ở Development mode, truy cập:
```
http://localhost:5001/swagger
```
