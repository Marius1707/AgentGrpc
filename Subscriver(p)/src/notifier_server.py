import grpc
from concurrent import futures
from generated import notify_pb2, notify_pb2_grpc

class NotifierService(notify_pb2_grpc.NotifierServicer):
    def Notify(self, request, context):
        print(f"Received notification: {request.content}")
        return notify_pb2.NotifyReply(isSuccess=True)

def serve():
    server = grpc.server(futures.ThreadPoolExecutor(max_workers=10))
    notify_pb2_grpc.add_NotifierServicer_to_server(NotifierService(), server)

    port = server.add_insecure_port('[::]:0')
    if port == 0:
        raise RuntimeError("No free port could be bound")

    server.start()
    print(f"Notifier gRPC server running on port {port}")
    return server, port
