package org.example;

import io.grpc.ManagedChannel;
import io.grpc.StatusRuntimeException;
import io.grpc.netty.shaded.io.grpc.netty.GrpcSslContexts;
import io.grpc.netty.shaded.io.grpc.netty.NettyChannelBuilder;
import grpcagent.PublisherGrpc;
import grpcagent.PublishReply;
import grpcagent.PublishRequest;

import javax.net.ssl.SSLException;
import java.io.File;
import java.util.Scanner;

public class PublisherClient {

    public static void main(String[] args) throws SSLException {

        String host = "localhost";
        int port = 5001;
        File certFile = new File("src/main/resources/localhost.cer");

        if (!certFile.exists()) {
            System.err.println("Certificate was not found : " + certFile.getAbsolutePath());
            return;
        }

        ManagedChannel channel = NettyChannelBuilder
                .forAddress(host, port)
                .sslContext(GrpcSslContexts.forClient()
                        .trustManager(certFile)
                        .build())
                .overrideAuthority("localhost")
                .build();

        PublisherGrpc.PublisherBlockingStub stub = PublisherGrpc.newBlockingStub(channel);
        Scanner scanner = new Scanner(System.in);

        System.out.println("Connected to Broker gRPC at " + host + ":" + port);
        System.out.println("Type 'exit' anytime to quit.");

        while (true) {
            System.out.print("\nEnter topic name: ");
            String topic = scanner.nextLine().trim();
            if (topic.equalsIgnoreCase("exit")) break;

            System.out.print("Enter message content: ");
            String content = scanner.nextLine().trim();
            if (content.equalsIgnoreCase("exit")) break;

            if (topic.isEmpty() || content.isEmpty()) {
                System.out.println("Topic and message cannot be empty!");
                continue;
            }

            PublishRequest request = PublishRequest.newBuilder()
                    .setName(topic)
                    .setContent(content)
                    .build();

            try {
                PublishReply reply = stub.publishMessage(request);
                System.out.println("Sent successfully: " + reply.getIsSuccess());
            } catch (StatusRuntimeException e) {
                System.err.println("gRPC error: " + e.getStatus().getDescription());
            } catch (Exception e) {
                System.err.println("General error: " + e.getMessage());
            }
        }

        System.out.println("\nClosing connection...");
        channel.shutdown();
    }
}
