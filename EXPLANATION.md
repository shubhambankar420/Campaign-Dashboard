1. State Management Strategy (Optimistic UI Updates)

Optimistic UI updates are a good user experience pattern because they make the application feel fast and responsive. Instead of waiting for the server to respond, the UI updates immediately when the user takes an action. This reduces perceived latency and gives instant feedback, which is especially important in dashboards or management screens.

The main challenge with optimistic updates is keeping the UI state consistent with the backend. If the API request fails, the UI needs to roll back to the previous state. This becomes more complex when multiple updates are triggered quickly, as it’s easy to overwrite or lose the correct previous state. Handling concurrent requests, race conditions, and error recovery carefully is important to avoid showing incorrect data to the user.

2. API Security

Using a static API key in a request header is simple and easy to implement, but it has several limitations. The key can be exposed in client-side code, reused by anyone who has it, and does not identify or authenticate individual users. There is also no way to control permissions or revoke access for a specific user.

In a real-world application, I would use token-based authentication such as JWT with OAuth or an identity provider. This allows proper user authentication, role-based authorization, token expiration, and better security control. It also scales well as the application grows and supports different user roles and access levels.

3. Performance Considerations

If the campaign list grows to thousands of items, the first performance issue would be rendering a large number of rows in the table, which can slow down the UI. To solve this, I would use list virtualization (for example, rendering only visible rows) or pagination to reduce the number of elements rendered at once.

The second issue would be unnecessary re-renders when state changes. Updating the entire list for a single campaign change can be expensive. This can be improved by using memoization techniques such as React.memo, useCallback, or splitting components so only the affected row re-renders.