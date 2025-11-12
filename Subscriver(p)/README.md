# Python gRPC Project

This project implements a gRPC service using Python. It includes both a client and a server, along with the necessary Protocol Buffers definitions.

## Project Structure

```
python-grpc-project
├── src
│   ├── client
│   │   └── client.py          # Implementation of the gRPC client
│   ├── server
│   │   └── server.py          # Implementation of the gRPC server
│   ├── protos
│   │   └── service.proto       # gRPC service and message definitions
│   └── generated               # Generated Python code from .proto files
├── tests
│   └── test_service.py         # Unit tests for the gRPC service
├── requirements.txt            # Project dependencies
├── setup.py                    # Packaging configuration
└── README.md                   # Project documentation
```

## Setup Instructions

1. Clone the repository:
   ```
   git clone <repository-url>
   cd python-grpc-project
   ```

2. Install the required dependencies:
   ```
   pip install -r requirements.txt
   ```

3. Generate the gRPC code from the `.proto` file:
   ```
   python -m grpc_tools.protoc -I./src/protos --python_out=./src/generated --grpc_python_out=./src/generated ./src/protos/service.proto
   ```

4. Run the server:
   ```
   python src/server/server.py
   ```

5. In a new terminal, run the client:
   ```
   python src/client/client.py
   ```

## Usage

- The server listens for incoming requests and the client can make requests to the defined services.
- Modify the `client.py` and `server.py` files to implement your specific service logic.

## License

This project is licensed under the MIT License.