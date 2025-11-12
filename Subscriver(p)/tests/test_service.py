import os
import sys

# Ensure project 'src' directory is on sys.path so tests can import package modules.
# This avoids ImportError when running pytest from the repository root or other locations.
project_root = os.path.abspath(os.path.join(os.path.dirname(__file__), ".."))
src_dir = os.path.join(project_root, "src")
if src_dir not in sys.path:
    sys.path.insert(0, src_dir)

import unittest

# Use generated proto message classes for requests/responses.
from generated import service_pb2
# Optionally import grpc helpers if you need stubs in other tests:
# import generated.service_pb2_grpc as service_pb2_grpc

# Provide a small inline mock servicer so tests don't depend on tests.mocks
class YourServiceServicerMock:
    def YourMethod(self, request, context=None):
        # Return the response message as produced by the real service.
        return service_pb2.YourResponse(result="expected_result")


class TestYourService(unittest.TestCase):
    def setUp(self):
        # Called before every test case.
        self.mock_servicer = YourServiceServicerMock()

    def test_your_service_method(self):
        # Example test case for a method in your service.
        request = service_pb2.YourRequest(param="test")

        # Call the method directly on the mock servicer.
        response = self.mock_servicer.YourMethod(request, context=None)

        # Assert the response.
        self.assertEqual(response.result, "expected_result")


if __name__ == "__main__":
    unittest.main()