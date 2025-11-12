import threading
from notifier_server import serve
from subscriber_client import subscribe_to_broker

def run_all():
    server, port = serve()

    broker_address = "127.0.0.1:5001"
    my_address = f"http://127.0.0.1:{port}"
    topic = input("Enter topic to subscribe: ").strip().lower()

    subscribe_to_broker(broker_address, my_address, topic)

    server.wait_for_termination()

if __name__ == "__main__":
    run_all()
