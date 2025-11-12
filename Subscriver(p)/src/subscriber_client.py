import grpc
from generated import subscribe_pb2, subscribe_pb2_grpc


def subscribe_to_broker(broker_address: str, my_address: str, topic: str):
    with open("broker_public.cer", "rb") as f:
        trusted_certs = f.read()

    credentials = grpc.ssl_channel_credentials(root_certificates=trusted_certs)
    options = (("grpc.ssl_target_name_override", "localhost"),)

    channel = grpc.secure_channel(broker_address, credentials, options)
    client = subscribe_pb2_grpc.SubscriberStub(channel)

    request = subscribe_pb2.SubscribeRequest(name=topic, address=my_address)

    try:
        response = client.Subscribe(request, timeout=5)
        print(f"Subscribed to topic '{topic}' -> {response.isSuccess}")
    except grpc.RpcError as e:
        print(f"Subscription failed: {e.details()} (code: {e.code()})")


if __name__ == "__main__":
    broker = "127.0.0.1:5001"  
    my_address = "https://127.0.0.1:50052"  
    topic = input("Enter topic name: ").strip().lower()
    subscribe_to_broker(broker, my_address, topic)
