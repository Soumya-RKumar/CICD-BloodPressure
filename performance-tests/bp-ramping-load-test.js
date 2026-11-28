
import http from 'k6/http';
import { check, sleep } from 'k6';

export const options = {
    stages: [
        { duration: '15s', target: 5 },
        { duration: '15s', target: 10 },
        { duration: '30s', target: 10 },
        { duration: '15s', target: 0 },
    ],

    thresholds: {
        http_req_duration: ['p(95)<500'],
        http_req_failed: ['rate<0.01'],
    },
};

export default function () {
    const response = http.get('http://localhost:5000');

    check(response, {
        'status is 200': (r) => r.status === 200,
        'homepage loaded': (r) =>
            r.body.includes('BP Category Calculator'),
    });

    sleep(1);
}
